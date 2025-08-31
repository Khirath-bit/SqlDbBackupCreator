using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlDbBackupCreator;
public record BackupSettings(string Connection, List<BackupDb> Backups);

public record BackupDb(string Db, string BackupDirectoryPath);