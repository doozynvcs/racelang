// Written by hand: the Rust that the compiler must emit for main.race.

//! Modbus RTU frames: fixed-width integers, bit manipulation, hex literals, a lookup table built
//! once with `static lazy`, checksums and asserts.

use race_std::{Error, ErrorClass, Failure};
use std::fmt;
use std::sync::LazyLock;

struct FrameError {
    base: Error,
}

impl fmt::Display for FrameError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("FrameError"))
    }
}

race_std::error_class!(FrameError);

struct TooShort {
    base: FrameError,
    length: i64,
}

impl fmt::Display for TooShort {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "the frame is too short: {} bytes", self.length)
    }
}

race_std::error_class!(TooShort);

struct BadCrc {
    base: FrameError,
    expected: u16,
    actual: u16,
}

impl fmt::Display for BadCrc {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(
            f,
            "bad CRC: expected 0x{:04X}, computed 0x{:04X}",
            self.expected, self.actual
        )
    }
}

race_std::error_class!(BadCrc);

struct UnsupportedFunction {
    base: FrameError,
    code: u8,
}

impl fmt::Display for UnsupportedFunction {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "function 0x{:02X} is not supported", self.code)
    }
}

race_std::error_class!(UnsupportedFunction);

#[derive(Debug, Clone, Copy, PartialEq)]
struct ReadRequest {
    slave: u8,
    start: u16,
    count: u16,
}

/// One entry per byte value, computed the first time a checksum is updated.
static CRC16_TABLE: LazyLock<[u16; 256]> = LazyLock::new(build_table);

/// A running CRC-16/MODBUS checksum: reflected polynomial 0xA001, initial value 0xFFFF.
#[derive(Debug, Clone)]
struct Crc16 {
    value: u16,
}

impl Crc16 {
    fn update(&mut self, data: &[u8]) {
        for &byte in data {
            self.value =
                (self.value >> 8) ^ CRC16_TABLE[((self.value ^ byte as u16) & 0xFF) as usize];
        }
    }
}

fn build_table() -> [u16; 256] {
    let mut table: [u16; 256] = [0; 256];
    for n in 0_i64..256 {
        let mut crc = n as u16;
        for _ in 0..8 {
            if crc & 1 != 0 {
                crc = (crc >> 1) ^ 0xA001;
            } else {
                crc >>= 1;
            }
        }
        table[n as usize] = crc;
    }
    table
}

fn crc16(data: &[u8]) -> u16 {
    let mut crc = Crc16 { value: 0xFFFF };
    crc.update(data);
    crc.value
}

/// Builds a "read holding registers" (function 0x03) request frame.
fn encode(request: ReadRequest) -> Vec<u8> {
    let mut frame: Vec<u8> = vec![
        request.slave,
        0x03,
        (request.start >> 8) as u8,
        (request.start & 0xFF) as u8,
        (request.count >> 8) as u8,
        (request.count & 0xFF) as u8,
    ];
    let crc = crc16(&frame);
    frame.push((crc & 0xFF) as u8);
    frame.push((crc >> 8) as u8);
    frame
}

fn decode(frame: &[u8]) -> Result<ReadRequest, Failure> {
    if frame.len() < 8 {
        return Err(Failure::from(TooShort {
            base: FrameError {
                base: Error::new(String::new(), None),
            },
            length: frame.len() as i64,
        })
        .at("decode (main.race:70)"));
    }
    let body = &frame[..frame.len() - 2];
    let expected = frame[frame.len() - 2] as u16 | ((frame[frame.len() - 1] as u16) << 8);
    let actual = crc16(body);
    if expected != actual {
        return Err(Failure::from(BadCrc {
            base: FrameError {
                base: Error::new(String::new(), None),
            },
            expected,
            actual,
        })
        .at("decode (main.race:75)"));
    }
    if frame[1] != 0x03 {
        return Err(Failure::from(UnsupportedFunction {
            base: FrameError {
                base: Error::new(String::new(), None),
            },
            code: frame[1],
        })
        .at("decode (main.race:77)"));
    }
    Ok(ReadRequest {
        slave: frame[0],
        start: ((frame[2] as u16) << 8) | frame[3] as u16,
        count: ((frame[4] as u16) << 8) | frame[5] as u16,
    })
}

fn hex(bytes: &[u8]) -> String {
    bytes
        .iter()
        .map(|b| format!("{b:02X}"))
        .collect::<Vec<String>>()
        .join(" ")
}

fn main() {
    assert!(
        crc16(&[0x01, 0x03, 0x00, 0x00, 0x00, 0x0A]) == 0xCDC5,
        "CRC-16/MODBUS reference vector"
    );

    let request = ReadRequest {
        slave: 0x11,
        start: 0x006B,
        count: 3,
    };
    let frame = encode(request);
    println!("TX: {}", hex(&frame));
    match decode(&frame) {
        Ok(decoded) => println!("RX ok: {decoded:?}"),
        Err(e) => println!("RX error: {e}"),
    }

    let mut corrupted = frame;
    corrupted[3] ^= 0x10;
    match decode(&corrupted) {
        Ok(_) => println!("corruption not detected!"),
        Err(e) => println!("RX error: {e}"),
    }
}
