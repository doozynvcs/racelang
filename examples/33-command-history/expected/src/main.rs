// Written by hand: the Rust that the compiler must emit for main.race.

//! A command history that `for` can walk through: the class implements `Iterable`, whose `iter` method is a
//! generator. It keeps the last commands only, and gives them from the most recent, as a shell's search does.

#[derive(Debug, Clone)]
struct History {
    entries: Vec<String>,
    capacity: i64,
}

impl History {
    fn add(&mut self, command: String) {
        if self.entries.len() as i64 == self.capacity {
            self.entries.remove(0);
        }
        self.entries.push(command);
    }

    /// The commands, the most recent first.
    fn iter(&self) -> HistoryIter<'_> {
        HistoryIter {
            history: self,
            i: 0,
            state: 0,
        }
    }
}

impl<'a> IntoIterator for &'a History {
    type Item = String;
    type IntoIter = HistoryIter<'a>;

    fn into_iter(self) -> HistoryIter<'a> {
        self.iter()
    }
}

struct HistoryIter<'a> {
    history: &'a History,
    i: usize,
    state: u8,
}

impl Iterator for HistoryIter<'_> {
    type Item = String;

    fn next(&mut self) -> Option<String> {
        loop {
            match self.state {
                0 => {
                    self.i = 0;
                    self.state = 1;
                }
                1 => {
                    if self.i >= self.history.entries.len() {
                        self.state = 3;
                        continue;
                    }
                    let index = self.history.entries.len() - 1 - self.i;
                    self.state = 2;
                    return Some(self.history.entries[index].clone());
                }
                2 => {
                    self.i += 1;
                    self.state = 1;
                }
                _ => return None,
            }
        }
    }
}

fn main() {
    let mut history = History {
        entries: Vec::new(),
        capacity: 3,
    };
    for command in ["ls", "cd src", "git status", "git diff", "git commit"] {
        history.add(command.to_string());
    }
    for command in &history {
        println!("{command}");
    }
    let git = history
        .iter()
        .filter(|command| command.starts_with("git"))
        .count();
    println!("{git} of them use git");
}
