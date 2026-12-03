//! The class `PyError`.

use crate::{Error, Failure};
use pyo3::{PyErr, Python};
use std::fmt;

/// The class `PyError`: an exception that a Python call raised.
pub struct PyError {
    base: Error,
    /// The exception.
    pub error: PyErr,
}

impl fmt::Display for PyError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        fmt::Display::fmt(&self.error, f)
    }
}

crate::error_class!(PyError {
    /// The Python traceback.
    fn details(&self) {
        Python::attach(|py| self.error.print(py));
    }
});

impl From<PyErr> for Failure {
    #[cold]
    fn from(error: PyErr) -> Self {
        let base = Error::new(String::new(), None);
        Failure::from(PyError { base, error })
    }
}
