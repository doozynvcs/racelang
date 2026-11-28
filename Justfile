#!/usr/bin/env -S just --justfile

[windows]
set shell := ["powershell.exe", "-NoLogo", "-Command"]

alias ff := format-full
alias r := restore

[group("checks")]
[doc("Check C# formatting (fails if any file needs formatting).")]
format-check:
    dotnet csharpier check .

[group("checks")]
[doc("Run the tests, including the golden examples (needs cargo and Python 3.14).")]
test:
    dotnet test

[group("dependencies")]
[doc("Restore .NET tools, workloads, and project dependencies.")]
restore:
    dotnet tool restore
    dotnet workload restore
    dotnet restore

[group("formatting")]
[doc("Format C# files.")]
format:
    dotnet csharpier format .

[group("formatting")]
[doc("Sort files, format them, then verify formatting (runs in order).")]
format-full: sort format format-check

[group("sorting")]
[doc("Sort .NET files with dotnet-sort.")]
sort:
    dotnet dotnet-sort -a=ri -s=a
