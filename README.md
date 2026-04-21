# FileReader Library

A flexible and extensible file reading library built in C#. It allows reading various file types while seamlessly supporting composable features such as dynamic encryption and role-based security.

## Architecture

This project strictly adheres to the **Strategy** and **Decorator** design patterns to achieve maximum extensibility without needing to modify existing code (Open-Closed Principle).

- **Core Readers (`IFileReader`)**: Reads the raw file contents (`TextFileReader`, `XmlFileReader`, `JsonFileReader`).
- **Strategies**: Specific interfaces to isolate logic:
  - `IEncryptionProvider` (e.g., `ReverseEncryptionProvider`)
  - `IRoleBasedSecurityProvider` (e.g., `DummyRoleBasedSecurityProvider`)
- **Decorators**: Wraps around *any* `IFileReader` to transparently add behaviors at runtime:
  - `EncryptedFileReader`
  - `SecureFileReader`

Because of this architecture, you can dynamically read an *Encrypted XML* or a *Secure JSON* file without having to create dedicated `EncryptedXmlFileReader` or `SecureJsonFileReader` classes.

## Getting Started

### CLI Application

A demonstration CLI application is included to show off the dynamic composability. It will interactively ask you which file type, encryption, and security settings you wish to apply.

To run it, use the following command from the repository root:
```bash
dotnet run --project FileReader.CLI/FileReader.CLI.csproj
```

### Running Tests

The `FileReader.Test` project contains unit tests that validate the core readers, decorators, and complex composition pipelines (e.g. Encrypted XML, Secure JSON).

To run the unit tests:
```bash
dotnet test FileReader.Test/FileReader.Test.csproj
```

## Git Versioning

This repository was implemented iteratively with the following tag history mapping to specific feature requests:
- `v1` - Text File Reading
- `v2` - XML File Reading
- `v3` - Encrypted Reading Strategy
- `v4` - Role-Based Security Strategy
- `v5` - Enabled Encrypted XML Reading
- `v6` - Enabled Secure Text Reading
- `v7` - JSON File Reading
- `v8` - Enabled Encrypted JSON Reading
- `v9` - Enabled Secure JSON Reading
- `bonus` - Interactive CLI App

---

## 👨‍💻 Author

**Marcos Eduardo**
- [GitHub: @m4rkos](https://github.com/m4rkos)