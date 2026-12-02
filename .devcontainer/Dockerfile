# The development environment of RaceLang: every tool at the version the repository pins (decision 0040), on x86-64
# and Arm64. VS Code Dev Containers and GitHub Codespaces build it from the repository root (devcontainer.json). It is
# for the contributors of RaceLang, not the toolchain that race will give its users.

# uv, from its official image; Dependabot updates both images of this file.
FROM ghcr.io/astral-sh/uv:0.13.12 AS uv

FROM mcr.microsoft.com/devcontainers/base:3.0.14-ubuntu26.04

# clang links race with Native AOT, build-essential gives cargo the C linker it calls, and .NET reads the languages
# and number formats of ICU.
RUN apt-get update \
    && apt-get install --yes --no-install-recommends build-essential clang libicu78 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=uv /uv /uvx /usr/local/bin/

# The files that pin the versions, read by the installers below.
COPY global.json rust-toolchain.toml .python-version /tmp/pins/

# .NET: the SDK of global.json.
ENV DOTNET_ROOT=/usr/share/dotnet \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1
RUN curl --fail --silent --show-error --location https://dot.net/v1/dotnet-install.sh --output /tmp/dotnet-install.sh \
    && bash /tmp/dotnet-install.sh --jsonfile /tmp/pins/global.json --install-dir "$DOTNET_ROOT" \
    && ln -s "$DOTNET_ROOT/dotnet" /usr/local/bin/dotnet \
    && rm /tmp/dotnet-install.sh

# Python: the free-threaded CPython of .python-version, for every user. cargo checks the Python examples against it.
ENV UV_PYTHON_INSTALL_DIR=/opt/python
RUN cd /tmp/pins && uv python install && ln -s "$(uv python find)" /usr/local/bin/python3t
ENV PYO3_PYTHON=/usr/local/bin/python3t

# Rust: rustup, then the toolchain of rust-toolchain.toml with its components.
USER vscode
ENV PATH=/home/vscode/.cargo/bin:$PATH
RUN curl --proto '=https' --tlsv1.2 --fail --silent --show-error https://sh.rustup.rs \
    | sh -s -- -y --no-modify-path --default-toolchain none --profile minimal \
    && cd /tmp/pins && rustup toolchain install

# The cache folders that devcontainer.json mounts as volumes: a new volume takes the owner of the folder it covers, so
# the user owns them, and their parents, rather than root.
RUN mkdir -p /home/vscode/.nuget/packages /home/vscode/.cargo/registry /home/vscode/.cache/uv
