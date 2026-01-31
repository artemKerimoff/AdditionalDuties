# shell for dotnet backend

{ pkgs ? import <nixpkgs> {} }:

pkgs.mkShell {
  # Core SDK/runtime and helpers
  packages = [
    pkgs.dotnet-sdk_9
    pkgs.postgresql
    pkgs.openssl
    pkgs.icu
    pkgs.zlib
  ];

  # Let dotnet tools/runtimes find their home
  DOTNET_ROOT = "${pkgs.dotnet-sdk_9}/share/dotnet";
  DOTNET_ROOT_x64 = "${pkgs.dotnet-sdk_9}/share/dotnet";

  shellHook = ''
    export PATH="$PATH:$HOME/.dotnet/tools"
    echo "dotnet SDK: $(dotnet --version)"
  '';
}
