// Written by hand: the Rust that the compiler must emit for main.race.

//! Build pipeline planning: topological sort (Kahn's algorithm), cycle detection, critical path.

use race_std::{Error, ErrorClass, Failure};
use std::collections::HashMap;
use std::fmt;

struct PlanError {
    base: Error,
}

impl fmt::Display for PlanError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("PlanError"))
    }
}

race_std::error_class!(PlanError);

struct UnknownTask {
    base: PlanError,
    name: String,
}

impl fmt::Display for UnknownTask {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "unknown task: {}", self.name)
    }
}

race_std::error_class!(UnknownTask);

struct Cycle {
    base: PlanError,
    tasks: Vec<String>,
}

impl fmt::Display for Cycle {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(
            f,
            "these tasks wait for each other: {}",
            self.tasks.join(", ")
        )
    }
}

race_std::error_class!(Cycle);

#[derive(Debug, Clone, PartialEq)]
struct Task {
    name: String,
    minutes: i64,
    needs: Vec<String>,
}

fn plan(tasks: &[Task]) -> Result<Vec<String>, Failure> {
    let mut waiting: HashMap<String, i64> = HashMap::new();
    let mut dependents: HashMap<String, Vec<String>> = HashMap::new();
    for task in tasks {
        waiting.insert(task.name.clone(), task.needs.len() as i64);
        for dep in &task.needs {
            if !tasks.iter().any(|t| t.name == *dep) {
                return Err(Failure::from(UnknownTask {
                    base: PlanError {
                        base: Error::new(String::new(), None),
                    },
                    name: dep.clone(),
                })
                .at("plan (main.race:26)"));
            }
            dependents
                .entry(dep.clone())
                .or_default()
                .push(task.name.clone());
        }
    }
    let mut ready: Vec<String> = tasks
        .iter()
        .filter(|t| t.needs.is_empty())
        .map(|t| t.name.clone())
        .collect();
    let mut order: Vec<String> = Vec::new();
    while !ready.is_empty() {
        ready.sort();
        let name = ready.remove(0);
        for next in dependents.get(&name).into_iter().flatten() {
            *waiting.entry(next.clone()).or_default() -= 1;
            if waiting[next] == 0 {
                ready.push(next.clone());
            }
        }
        order.push(name);
    }
    if order.len() != tasks.len() {
        return Err(Failure::from(Cycle {
            base: PlanError {
                base: Error::new(String::new(), None),
            },
            tasks: tasks
                .iter()
                .map(|t| t.name.clone())
                .filter(|n| !order.contains(n))
                .collect(),
        })
        .at("plan (main.race:39)"));
    }
    Ok(order)
}

/// Total time when every task starts as soon as its dependencies finish.
fn critical_path(tasks: &[Task], order: &[String]) -> i64 {
    let mut finish: HashMap<String, i64> = HashMap::new();
    for name in order {
        if let Some(task) = tasks.iter().find(|t| t.name == *name) {
            let start = task.needs.iter().map(|dep| finish[dep]).max().unwrap_or(0);
            finish.insert(name.clone(), start + task.minutes);
        }
    }
    finish.values().copied().max().unwrap_or(0)
}

fn main() {
    let pipeline = vec![
        Task {
            name: "checkout".to_string(),
            minutes: 1,
            needs: Vec::new(),
        },
        Task {
            name: "install".to_string(),
            minutes: 4,
            needs: vec!["checkout".to_string()],
        },
        Task {
            name: "lint".to_string(),
            minutes: 2,
            needs: vec!["install".to_string()],
        },
        Task {
            name: "unit-tests".to_string(),
            minutes: 6,
            needs: vec!["install".to_string()],
        },
        Task {
            name: "build".to_string(),
            minutes: 5,
            needs: vec!["install".to_string()],
        },
        Task {
            name: "integration-tests".to_string(),
            minutes: 9,
            needs: vec!["build".to_string()],
        },
        Task {
            name: "package".to_string(),
            minutes: 2,
            needs: vec![
                "build".to_string(),
                "unit-tests".to_string(),
                "lint".to_string(),
            ],
        },
        Task {
            name: "deploy".to_string(),
            minutes: 3,
            needs: vec!["package".to_string(), "integration-tests".to_string()],
        },
    ];
    match plan(&pipeline) {
        Ok(order) => {
            println!("Run order: {}", order.join(", "));
            println!(
                "One worker: {} min",
                pipeline.iter().map(|t| t.minutes).sum::<i64>()
            );
            println!(
                "Unlimited workers: {} min",
                critical_path(&pipeline, &order)
            );
        }
        Err(e) => println!("Cannot plan: {e}"),
    }

    let broken = vec![
        Task {
            name: "a".to_string(),
            minutes: 1,
            needs: vec!["c".to_string()],
        },
        Task {
            name: "b".to_string(),
            minutes: 1,
            needs: vec!["a".to_string()],
        },
        Task {
            name: "c".to_string(),
            minutes: 1,
            needs: vec!["b".to_string()],
        },
        Task {
            name: "d".to_string(),
            minutes: 1,
            needs: Vec::new(),
        },
    ];
    match plan(&broken) {
        Ok(_) => println!("unexpected success"),
        Err(e) if e.is::<Cycle>() => {
            println!("Cycle between: {}", e.get::<Cycle>().tasks.join(", "))
        }
        Err(e) => println!("Cannot plan: {e}"),
    }
}
