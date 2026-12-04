// Written by hand: the Rust that the compiler must emit for main.race.

//! Delivery routing with Dijkstra's algorithm: a graph as a `Map`, a `Set`, optionals and path
//! reconstruction.

use std::collections::HashMap;
use std::collections::HashSet;

#[derive(Debug, Clone, PartialEq)]
struct Road {
    to: String,
    minutes: f64,
}

/// The closest node that has not been visited yet.
fn next_node(distance: &HashMap<String, f64>, visited: &HashSet<String>) -> Option<String> {
    let mut best: Option<String> = None;
    let mut best_distance = f64::INFINITY;
    for (node, &d) in distance {
        if !visited.contains(node) && d < best_distance {
            best = Some(node.clone());
            best_distance = d;
        }
    }
    best
}

fn shortest_path(
    graph: &HashMap<String, Vec<Road>>,
    start: &str,
    goal: &str,
) -> Option<(f64, Vec<String>)> {
    let mut distance: HashMap<String, f64> = HashMap::from([(start.to_string(), 0.0)]);
    let mut previous: HashMap<String, String> = HashMap::new();
    let mut visited: HashSet<String> = HashSet::new();
    while let Some(node) = next_node(&distance, &visited) {
        if node == goal {
            let mut path = vec![goal.to_string()];
            let mut cursor = goal.to_string();
            while let Some(step) = previous.get(&cursor) {
                path.insert(0, step.clone());
                cursor = step.clone();
            }
            return Some((distance[goal], path));
        }
        visited.insert(node.clone());
        for road in graph.get(&node).into_iter().flatten() {
            let candidate = distance[&node] + road.minutes;
            if candidate < distance.get(&road.to).copied().unwrap_or(f64::INFINITY) {
                distance.insert(road.to.clone(), candidate);
                previous.insert(road.to.clone(), node.clone());
            }
        }
    }
    None
}

fn main() {
    let roads = vec![
        ("Depot", "Market", 7.0),
        ("Depot", "Station", 9.0),
        ("Depot", "Harbor", 14.0),
        ("Market", "Station", 10.0),
        ("Market", "School", 15.0),
        ("Station", "School", 11.0),
        ("Station", "Harbor", 2.0),
        ("School", "Hospital", 6.0),
        ("Harbor", "Hospital", 9.0),
    ];
    let mut graph: HashMap<String, Vec<Road>> = HashMap::new();
    for (a, b, minutes) in roads {
        graph.entry(a.to_string()).or_default().push(Road {
            to: b.to_string(),
            minutes,
        });
        graph.entry(b.to_string()).or_default().push(Road {
            to: a.to_string(),
            minutes,
        });
    }
    for goal in ["Hospital", "School", "Airport"] {
        match shortest_path(&graph, "Depot", goal) {
            Some((minutes, path)) => {
                println!("{goal:<9} {minutes:>5.1} min  {}", path.join(" -> "))
            }
            None => println!("{goal:<9} unreachable"),
        }
    }
}
