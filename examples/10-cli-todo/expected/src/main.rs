// Written by hand: the Rust that the compiler must emit for main.race.

//! Command-line todo list: arguments, enums with data, `match`, and a text file as storage.

use race_std::{At, Error, Failure};
use std::env;
use std::fs;
use std::path::Path;

const DB: &str = "todo.txt";

#[derive(Debug, Clone, PartialEq)]
enum Command {
    Add { title: String },
    Done { id: i64 },
    List,
    Help,
}

#[derive(Debug, Clone, PartialEq)]
struct Task {
    done: bool,
    title: String,
}

fn parse_command(args: &[String]) -> Command {
    if args.len() >= 2 && args[0] == "add" {
        return Command::Add {
            title: args[1..].join(" "),
        };
    }
    if args.len() == 2 && args[0] == "done" {
        if let Ok(id) = args[1].parse::<i64>() {
            return Command::Done { id };
        }
    }
    if args.is_empty() || args[0] == "list" {
        return Command::List;
    }
    Command::Help
}

fn load() -> Result<Vec<Task>, Failure> {
    if !Path::new(DB).exists() {
        return Ok(Vec::new());
    }
    let content = fs::read_to_string(DB).at("load (main.race:31)")?;
    Ok(content
        .lines()
        .filter(|line| line.chars().count() >= 4)
        .map(|line| Task {
            done: line.starts_with("[x]"),
            title: race_std::slice(line, 4..).to_string(),
        })
        .collect())
}

fn save(tasks: &[Task]) -> Result<(), Failure> {
    let mut content = String::new();
    for task in tasks {
        let mark = if task.done { "x" } else { " " };
        content += &format!("[{mark}] {}\n", task.title);
    }
    fs::write(DB, content).at("save (main.race:42)")?;
    Ok(())
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let mut tasks = load().at("main (main.race:45)")?;
    match parse_command(&env::args().skip(1).collect::<Vec<String>>()) {
        Command::Add { title } => {
            tasks.push(Task {
                done: false,
                title: title.clone(),
            });
            save(&tasks).at("main (main.race:49)")?;
            println!("Added #{}: {title}", tasks.len());
        }
        Command::Done { id } => {
            if id < 1 || id > tasks.len() as i64 {
                return Err(
                    Failure::from(Error::new(format!("There is no task #{id}"), None))
                        .at("main (main.race:53)"),
                );
            }
            tasks[(id - 1) as usize].done = true;
            save(&tasks).at("main (main.race:55)")?;
            println!("Completed #{id}: {}", tasks[(id - 1) as usize].title);
        }
        Command::List => {
            for (index, task) in tasks.iter().enumerate() {
                let mark = if task.done { "x" } else { " " };
                println!("{}. [{mark}] {}", index + 1, task.title);
            }
            if tasks.is_empty() {
                println!("Nothing to do.");
            }
        }
        Command::Help => println!("usage: todo [list | add <title> | done <id>]"),
    }
    Ok(())
}
