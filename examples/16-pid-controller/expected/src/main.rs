// Written by hand: the Rust that the compiler must emit for main.race.

//! PID controller regulating a water tank: classes whose methods change their state, clamping, a
//! simulation loop.

#[derive(Debug, Clone)]
struct Pid {
    kp: f64,
    ki: f64,
    kd: f64,
    integral: f64,
    previous_error: f64,
    output_min: f64,
    output_max: f64,
}

impl Pid {
    fn update(&mut self, setpoint: f64, measured: f64, dt: f64) -> f64 {
        let error = setpoint - measured;
        let derivative = (error - self.previous_error) / dt;
        self.previous_error = error;
        let next_integral = self.integral + error * dt;
        let output = self.kp * error + self.ki * next_integral + self.kd * derivative;
        let clamped = output.clamp(self.output_min, self.output_max);
        if clamped == output {
            self.integral = next_integral;
        }
        clamped
    }
}

#[derive(Debug, Clone)]
struct Tank {
    level: f64,
    area: f64,
    outflow: f64,
}

impl Tank {
    fn step(&mut self, valve_percent: f64, dt: f64) {
        let inflow = valve_percent / 100.0 * 0.05;
        let out = self.outflow * self.level.sqrt();
        self.level = (self.level + (inflow - out) / self.area * dt).max(0.0);
    }
}

fn main() {
    let mut pid = Pid {
        kp: 40.0,
        ki: 2.0,
        kd: 5.0,
        integral: 0.0,
        previous_error: 0.0,
        output_min: 0.0,
        output_max: 100.0,
    };
    let mut tank = Tank {
        level: 0.5,
        area: 2.0,
        outflow: 0.02,
    };
    let setpoint: f64 = 2.0;
    let dt: f64 = 0.5;
    for tick in 0_i64..1_201 {
        let valve = pid.update(setpoint, tank.level, dt);
        tank.step(valve, dt);
        if tick % 120 == 0 {
            println!(
                "t={:>5.0}s  level {:.3} m  valve {valve:>5.1}%",
                tick as f64 * dt,
                tank.level
            );
        }
    }
}
