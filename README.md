# Atlassian Cloud Backups Tool

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13-239120)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A .NET 10 library and console application for automated backups of Atlassian Cloud services (JIRA, Confluence, and BitBucket).

## Original Source

This project is a fork of the original work by **[Greg Roberts](https://github.com/gsroberts)**:
- **Original Repository**: [https://github.com/gsroberts/atlassian-cloud-backup-tool](https://github.com/gsroberts/atlassian-cloud-backup-tool)

The original implementation was inspired by and duplicates the functionality of the PowerShell script published (but not maintained) by Atlassian for backing up its cloud offerings.

## Features

- **JIRA Cloud Backup**: Automated backup with progress monitoring
- **Confluence Cloud Backup**: Wiki and attachment backup support
- **BitBucket Repository Backup**: Bare-clone backup of all repositories (preserves full Git history)
- **Automatic Archival**: Configurable backup retention and archival policies
- **Environment Variable Support**: Secure credential handling via environment variables
- **Thread-Safe Logging**: Concurrent logging support for parallel operations
- **Timeout Protection**: Prevents infinite loops with configurable timeout limits

## Requirements

- .NET 10.0 SDK or later
- Atlassian Cloud account with API token
- Write access to backup destination directories

## Getting Started

### Installation

Clone the repository and build:

```bash
git clone https://github.com/talessio-gmbh/atlassian-cloud-backup-tool.git
cd atlassian-cloud-backup-tool
dotnet build
```

### Configuration

#### Option 1: Environment Variables (Recommended for Security)

Set the following environment variables:

```bash
export ATLASSIAN_CLOUD_ACCOUNT="your-account-name"
export ATLASSIAN_USERNAME="your-email@example.com"
export ATLASSIAN_API_TOKEN="your-api-token"
```

#### Option 2: Configuration File

Create an `appsettings.json` file in the same directory as the executable:

```json
{
  "cloudAccount": "your-account-name",
  "userName": "your-email@example.com",
  "password": "your-api-token",
  "jiraBackupConfig": {
    "authUrl": "rest/auth/1/session",
    "backupProgressUrl": "rest/backup/1/export/getprogress",
    "backupTriggerUrl": "rest/backup/1/export/runbackup",
    "baseUrl": "https://{0}.atlassian.net/",
    "destination": "/backup-location/jira",
    "downloadUrlBase": "",
    "fileName": "jira-backup-{0}.zip",
    "backupsToKeep": 7,
    "maxAgeArchivedBackups": 30
  },
  "confluenceBackupConfig": {
    "authUrl": "rest/auth/1/session",
    "backupProgressUrl": "wiki/rest/backup/1/export/getprogress",
    "backupTriggerUrl": "wiki/rest/backup/1/export/runbackup",
    "baseUrl": "https://{0}.atlassian.net/",
    "destination": "/backup-location/confluence",
    "downloadUrlBase": "wiki/download/",
    "fileName": "confluence-backup-{0}.zip",
    "backupsToKeep": 7,
    "maxAgeArchivedBackups": 30
  },
  "bitbucketBackupConfig": {
    "backupRepoWikis": true,
    "destination": "/backup-location/bitbucket",
    "password": "your-bitbucket-app-password",
    "teamName": "your-team-name",
    "user": "your-bitbucket-username",
    "userName": "your-email@example.com",
    "useTeam": true
  }
}
```

> **Security Note**: Environment variables take precedence over config file values. For production use, prefer environment variables to avoid storing credentials in files.

### Obtaining API Tokens

- **JIRA/Confluence**: Generate an API token via the [Atlassian Account Settings](https://id.atlassian.com/manage-profile/security/api-tokens). See [API Tokens Documentation](https://confluence.atlassian.com/cloud/api-tokens-938839638.html) for details.
- **BitBucket**: Create an App Password in your [BitBucket Settings](https://bitbucket.org/account/settings/app-passwords/).

### Usage

Run the backup tool with the desired options:

```bash
dotnet AtlassianCloudBackupsTool.dll /backupJira /backupConfluence /backupBitBucket /logPath:/backup-location /logFileName:backup.log
```

#### Available Parameters

| Parameter | Description |
|-----------|-------------|
| `/backupJira` | Enable JIRA backup |
| `/backupConfluence` | Enable Confluence backup |
| `/backupBitBucket` | Enable BitBucket repository backup |
| `/logPath:<path>` | Directory for log files (defaults to system temp) |
| `/logFileName:<name>` | Log file name (defaults to `atlassian-cloud-backup-tool.log`) |
| `/runCleanUpOnly` | Only run the archival process, skip backups |

### File Path Formats

- **Unix/Linux/macOS**: `/backup-location/jira`
- **Windows**: `c:\\backup-location\\jira` (escape backslashes in JSON)

## Architecture

```
AtlassianCloudBackups.sln
├── AtlassianCloudBackupsLibrary/     # Core library
│   ├── BackupAtlassianService.cs     # V1 backup service (Confluence)
│   ├── BackupAtlassianServiceV2.cs   # V2 backup service (JIRA with task ID)
│   ├── BackupBitBucketService.cs     # BitBucket repository backup
│   ├── IBackupJob.cs                 # Backup job interface
│   └── Helpers/Logger.cs             # Thread-safe logging
└── AtlassianCloudBackupsTool/        # Console application
    └── Program.cs                    # Entry point
```

## Recent Changes (v2.0)

### Upgraded to .NET 10 / C# 13
- Modern language features and improved performance
- Nullable reference types enabled
- Updated all NuGet packages to latest versions

### Security Improvements
- Environment variable support for credentials
- Thread-safe logging implementation
- Timeout protection for backup operations (2-hour max)
- Proper async/await patterns (no blocking calls)
- Fixed HttpClient disposal issues

### Bug Fixes
- Fixed potential infinite loops in backup progress monitoring
- Fixed NullReferenceException in JSON parsing
- Fixed typo in default log filename
- Fixed inconsistent service name casing

## Optimization Recommendations

For further improvements, consider:

1. **IHttpClientFactory**: Replace direct HttpClient usage with `IHttpClientFactory` for better connection pooling and resilience
2. **Polly Integration**: Add retry policies with exponential backoff for transient failures
3. **Structured Logging**: Migrate to `Microsoft.Extensions.Logging` with Serilog for better log aggregation
4. **Health Checks**: Add health check endpoints for monitoring backup status
5. **Metrics**: Integrate with Prometheus/OpenTelemetry for observability
6. **Parallel Backups**: Enable concurrent backups for independent services
7. **Compression**: Add optional compression for backup storage optimization
8. **Encryption**: Add at-rest encryption for sensitive backup data

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Original implementation by [Greg Roberts](https://github.com/gsroberts)
- Inspired by Atlassian's backup PowerShell scripts
