using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veritas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialVeritasSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DimDate",
                columns: table => new
                {
                    DateKey = table.Column<int>(type: "int", nullable: false),
                    FullDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DayName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Month = table.Column<byte>(type: "tinyint", nullable: false),
                    Quarter = table.Column<byte>(type: "tinyint", nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimDate", x => x.DateKey);
                });

            migrationBuilder.CreateTable(
                name: "DimLocation",
                columns: table => new
                {
                    LocationKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Province = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Suburb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "char(4)", unicode: false, fixedLength: true, maxLength: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimLocation", x => x.LocationKey);
                });

            migrationBuilder.CreateTable(
                name: "SourceSystem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExpectedFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceSystem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChainSeq = table.Column<long>(type: "bigint", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UserNameSnapshot = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    HashVersion = table.Column<byte>(type: "tinyint", nullable: false),
                    PrevHash = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false),
                    Hash = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LoadBatch",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceSystemId = table.Column<int>(type: "int", nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    FileChecksum = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RowsReceived = table.Column<int>(type: "int", nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoadBatch", x => x.Id);
                    table.UniqueConstraint("AK_LoadBatch_Id_SourceSystemId", x => new { x.Id, x.SourceSystemId });
                    table.ForeignKey(
                        name: "FK_LoadBatch_AspNetUsers_UploadedBy",
                        column: x => x.UploadedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoadBatch_SourceSystem_SourceSystemId",
                        column: x => x.SourceSystemId,
                        principalTable: "SourceSystem",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RuleSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceSystemId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleSet", x => x.Id);
                    table.UniqueConstraint("AK_RuleSet_Id_SourceSystemId", x => new { x.Id, x.SourceSystemId });
                    table.ForeignKey(
                        name: "FK_RuleSet_SourceSystem_SourceSystemId",
                        column: x => x.SourceSystemId,
                        principalTable: "SourceSystem",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StagingRecord",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<long>(type: "bigint", nullable: false),
                    RowNumber = table.Column<int>(type: "int", nullable: false),
                    RawPayload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowHash = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false),
                    IngestedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StagingRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StagingRecord_LoadBatch_BatchId",
                        column: x => x.BatchId,
                        principalTable: "LoadBatch",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RuleSetVersion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleSetId = table.Column<int>(type: "int", nullable: false),
                    SourceSystemId = table.Column<int>(type: "int", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActivatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RetiredAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    ContentHash = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleSetVersion", x => x.Id);
                    table.UniqueConstraint("AK_RuleSetVersion_Id_SourceSystemId", x => new { x.Id, x.SourceSystemId });
                    table.ForeignKey(
                        name: "FK_RuleSetVersion_AspNetUsers_ActivatedBy",
                        column: x => x.ActivatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RuleSetVersion_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RuleSetVersion_RuleSet_RuleSetId_SourceSystemId",
                        columns: x => new { x.RuleSetId, x.SourceSystemId },
                        principalTable: "RuleSet",
                        principalColumns: new[] { "Id", "SourceSystemId" });
                });

            migrationBuilder.CreateTable(
                name: "CategoryMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RawValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CanonicalValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryMapping_RuleSetVersion_RuleSetVersionId",
                        column: x => x.RuleSetVersionId,
                        principalTable: "RuleSetVersion",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CleaningRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    TargetField = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RuleType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Pattern = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Replacement = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ExecutionOrder = table.Column<int>(type: "int", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CleaningRule", x => x.Id);
                    table.UniqueConstraint("AK_CleaningRule_Id_RuleSetVersionId", x => new { x.Id, x.RuleSetVersionId });
                    table.ForeignKey(
                        name: "FK_CleaningRule_RuleSetVersion_RuleSetVersionId",
                        column: x => x.RuleSetVersionId,
                        principalTable: "RuleSetVersion",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProcessingRun",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<long>(type: "bigint", nullable: false),
                    SourceSystemId = table.Column<int>(type: "int", nullable: false),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    TriggeredBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    AttemptNo = table.Column<short>(type: "smallint", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowsClean = table.Column<int>(type: "int", nullable: true),
                    RowsRepaired = table.Column<int>(type: "int", nullable: true),
                    RowsQuarantined = table.Column<int>(type: "int", nullable: true),
                    RowsRejected = table.Column<int>(type: "int", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessingRun", x => x.Id);
                    table.UniqueConstraint("AK_ProcessingRun_Id_RuleSetVersionId", x => new { x.Id, x.RuleSetVersionId });
                    table.ForeignKey(
                        name: "FK_ProcessingRun_AspNetUsers_TriggeredBy",
                        column: x => x.TriggeredBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessingRun_LoadBatch_BatchId_SourceSystemId",
                        columns: x => new { x.BatchId, x.SourceSystemId },
                        principalTable: "LoadBatch",
                        principalColumns: new[] { "Id", "SourceSystemId" });
                    table.ForeignKey(
                        name: "FK_ProcessingRun_RuleSetVersion_RuleSetVersionId_SourceSystemId",
                        columns: x => new { x.RuleSetVersionId, x.SourceSystemId },
                        principalTable: "RuleSetVersion",
                        principalColumns: new[] { "Id", "SourceSystemId" });
                });

            migrationBuilder.CreateTable(
                name: "BatchStageRun",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessingRunId = table.Column<long>(type: "bigint", nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowsIn = table.Column<int>(type: "int", nullable: true),
                    RowsOut = table.Column<int>(type: "int", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchStageRun", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BatchStageRun_ProcessingRun_ProcessingRunId",
                        column: x => x.ProcessingRunId,
                        principalTable: "ProcessingRun",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CleanedRecord",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StagingRecordId = table.Column<long>(type: "bigint", nullable: false),
                    ProcessingRunId = table.Column<long>(type: "bigint", nullable: false),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    DuplicateOfId = table.Column<long>(type: "bigint", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IdNumber = table.Column<string>(type: "char(13)", unicode: false, fixedLength: true, maxLength: 13, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CleanedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CleanedRecord", x => x.Id);
                    table.UniqueConstraint("AK_CleanedRecord_Id_ProcessingRunId", x => new { x.Id, x.ProcessingRunId });
                    table.UniqueConstraint("AK_CleanedRecord_Id_RuleSetVersionId", x => new { x.Id, x.RuleSetVersionId });
                    table.ForeignKey(
                        name: "FK_CleanedRecord_CleanedRecord_DuplicateOfId_ProcessingRunId",
                        columns: x => new { x.DuplicateOfId, x.ProcessingRunId },
                        principalTable: "CleanedRecord",
                        principalColumns: new[] { "Id", "ProcessingRunId" });
                    table.ForeignKey(
                        name: "FK_CleanedRecord_ProcessingRun_ProcessingRunId_RuleSetVersionId",
                        columns: x => new { x.ProcessingRunId, x.RuleSetVersionId },
                        principalTable: "ProcessingRun",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                    table.ForeignKey(
                        name: "FK_CleanedRecord_StagingRecord_StagingRecordId",
                        column: x => x.StagingRecordId,
                        principalTable: "StagingRecord",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QualityMetric",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessingRunId = table.Column<long>(type: "bigint", nullable: false),
                    StageRunId = table.Column<long>(type: "bigint", nullable: true),
                    MetricName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    ThresholdValue = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    ComparisonOperator = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Passed = table.Column<bool>(type: "bit", nullable: false),
                    MeasuredAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityMetric", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityMetric_BatchStageRun_StageRunId",
                        column: x => x.StageRunId,
                        principalTable: "BatchStageRun",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QualityMetric_ProcessingRun_ProcessingRunId",
                        column: x => x.ProcessingRunId,
                        principalTable: "ProcessingRun",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DimCustomer",
                columns: table => new
                {
                    CustomerKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceSystemId = table.Column<int>(type: "int", nullable: false),
                    CleanedRecordId = table.Column<long>(type: "bigint", nullable: true),
                    BusinessKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValue: new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    IsCurrent = table.Column<bool>(type: "bit", nullable: false),
                    RowHash = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimCustomer", x => x.CustomerKey);
                    table.ForeignKey(
                        name: "FK_DimCustomer_CleanedRecord_CleanedRecordId",
                        column: x => x.CleanedRecordId,
                        principalTable: "CleanedRecord",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DimCustomer_SourceSystem_SourceSystemId",
                        column: x => x.SourceSystemId,
                        principalTable: "SourceSystem",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuarantineItem",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CleanedRecordId = table.Column<long>(type: "bigint", nullable: false),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AssignedTo = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ResolvedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuarantineItem", x => x.Id);
                    table.UniqueConstraint("AK_QuarantineItem_Id_RuleSetVersionId", x => new { x.Id, x.RuleSetVersionId });
                    table.ForeignKey(
                        name: "FK_QuarantineItem_AspNetUsers_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuarantineItem_AspNetUsers_ResolvedBy",
                        column: x => x.ResolvedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuarantineItem_CleanedRecord_CleanedRecordId_RuleSetVersionId",
                        columns: x => new { x.CleanedRecordId, x.RuleSetVersionId },
                        principalTable: "CleanedRecord",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                });

            migrationBuilder.CreateTable(
                name: "RuleApplication",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CleanedRecordId = table.Column<long>(type: "bigint", nullable: false),
                    CleaningRuleId = table.Column<int>(type: "int", nullable: false),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppliedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RuleApplication", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RuleApplication_CleanedRecord_CleanedRecordId_RuleSetVersionId",
                        columns: x => new { x.CleanedRecordId, x.RuleSetVersionId },
                        principalTable: "CleanedRecord",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                    table.ForeignKey(
                        name: "FK_RuleApplication_CleaningRule_CleaningRuleId_RuleSetVersionId",
                        columns: x => new { x.CleaningRuleId, x.RuleSetVersionId },
                        principalTable: "CleaningRule",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                });

            migrationBuilder.CreateTable(
                name: "FactCustomerActivity",
                columns: table => new
                {
                    FactId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerKey = table.Column<int>(type: "int", nullable: false),
                    DateKey = table.Column<int>(type: "int", nullable: false),
                    LocationKey = table.Column<int>(type: "int", nullable: false),
                    CleanedRecordId = table.Column<long>(type: "bigint", nullable: false),
                    ProcessingRunId = table.Column<long>(type: "bigint", nullable: false),
                    Measure1 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Measure2 = table.Column<int>(type: "int", nullable: true),
                    LoadedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactCustomerActivity", x => x.FactId);
                    table.ForeignKey(
                        name: "FK_FactCustomerActivity_CleanedRecord_CleanedRecordId_ProcessingRunId",
                        columns: x => new { x.CleanedRecordId, x.ProcessingRunId },
                        principalTable: "CleanedRecord",
                        principalColumns: new[] { "Id", "ProcessingRunId" });
                    table.ForeignKey(
                        name: "FK_FactCustomerActivity_DimCustomer_CustomerKey",
                        column: x => x.CustomerKey,
                        principalTable: "DimCustomer",
                        principalColumn: "CustomerKey");
                    table.ForeignKey(
                        name: "FK_FactCustomerActivity_DimDate_DateKey",
                        column: x => x.DateKey,
                        principalTable: "DimDate",
                        principalColumn: "DateKey");
                    table.ForeignKey(
                        name: "FK_FactCustomerActivity_DimLocation_LocationKey",
                        column: x => x.LocationKey,
                        principalTable: "DimLocation",
                        principalColumn: "LocationKey");
                });

            migrationBuilder.CreateTable(
                name: "QuarantineFailure",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuarantineItemId = table.Column<long>(type: "bigint", nullable: false),
                    RuleSetVersionId = table.Column<int>(type: "int", nullable: false),
                    CleaningRuleId = table.Column<int>(type: "int", nullable: true),
                    StageRunId = table.Column<long>(type: "bigint", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FailedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuarantineFailure", x => x.Id);
                    table.UniqueConstraint("AK_QuarantineFailure_Id_QuarantineItemId", x => new { x.Id, x.QuarantineItemId });
                    table.ForeignKey(
                        name: "FK_QuarantineFailure_BatchStageRun_StageRunId",
                        column: x => x.StageRunId,
                        principalTable: "BatchStageRun",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuarantineFailure_CleaningRule_CleaningRuleId_RuleSetVersionId",
                        columns: x => new { x.CleaningRuleId, x.RuleSetVersionId },
                        principalTable: "CleaningRule",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                    table.ForeignKey(
                        name: "FK_QuarantineFailure_QuarantineItem_QuarantineItemId_RuleSetVersionId",
                        columns: x => new { x.QuarantineItemId, x.RuleSetVersionId },
                        principalTable: "QuarantineItem",
                        principalColumns: new[] { "Id", "RuleSetVersionId" });
                });

            migrationBuilder.CreateTable(
                name: "ReviewAction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuarantineItemId = table.Column<long>(type: "bigint", nullable: false),
                    QuarantineFailureId = table.Column<long>(type: "bigint", nullable: true),
                    ActionedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ToStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActionedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewAction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewAction_AspNetUsers_ActionedBy",
                        column: x => x.ActionedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReviewAction_QuarantineFailure_QuarantineFailureId_QuarantineItemId",
                        columns: x => new { x.QuarantineFailureId, x.QuarantineItemId },
                        principalTable: "QuarantineFailure",
                        principalColumns: new[] { "Id", "QuarantineItemId" });
                    table.ForeignKey(
                        name: "FK_ReviewAction_QuarantineItem_QuarantineItemId",
                        column: x => x.QuarantineItemId,
                        principalTable: "QuarantineItem",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ChainSeq",
                table: "AuditLogs",
                column: "ChainSeq",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType_EntityId_OccurredAt",
                table: "AuditLogs",
                columns: new[] { "EntityType", "EntityId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchStageRun_ProcessingRunId_Stage",
                table: "BatchStageRun",
                columns: new[] { "ProcessingRunId", "Stage" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryMapping_RuleSetVersionId_FieldName_RawValue",
                table: "CategoryMapping",
                columns: new[] { "RuleSetVersionId", "FieldName", "RawValue" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CleanedRecord_DuplicateOfId_ProcessingRunId",
                table: "CleanedRecord",
                columns: new[] { "DuplicateOfId", "ProcessingRunId" });

            migrationBuilder.CreateIndex(
                name: "IX_CleanedRecord_ProcessingRunId_RuleSetVersionId",
                table: "CleanedRecord",
                columns: new[] { "ProcessingRunId", "RuleSetVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_CleanedRecord_StagingRecordId_ProcessingRunId",
                table: "CleanedRecord",
                columns: new[] { "StagingRecordId", "ProcessingRunId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CleaningRule_RuleSetVersionId_ExecutionOrder",
                table: "CleaningRule",
                columns: new[] { "RuleSetVersionId", "ExecutionOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CleaningRule_RuleSetVersionId_TargetField_RuleType_Pattern",
                table: "CleaningRule",
                columns: new[] { "RuleSetVersionId", "TargetField", "RuleType", "Pattern" },
                unique: true,
                filter: "[Pattern] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_CleanedRecordId",
                table: "DimCustomer",
                column: "CleanedRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_SourceSystemId_BusinessKey",
                table: "DimCustomer",
                columns: new[] { "SourceSystemId", "BusinessKey" });

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_SourceSystemId_BusinessKey_ValidFrom",
                table: "DimCustomer",
                columns: new[] { "SourceSystemId", "BusinessKey", "ValidFrom" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DimDate_FullDate",
                table: "DimDate",
                column: "FullDate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DimLocation_Province_City_Suburb_PostalCode",
                table: "DimLocation",
                columns: new[] { "Province", "City", "Suburb", "PostalCode" },
                unique: true,
                filter: "[Suburb] IS NOT NULL AND [PostalCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_CleanedRecordId",
                table: "FactCustomerActivity",
                column: "CleanedRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_CleanedRecordId_ProcessingRunId",
                table: "FactCustomerActivity",
                columns: new[] { "CleanedRecordId", "ProcessingRunId" });

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_CustomerKey",
                table: "FactCustomerActivity",
                column: "CustomerKey");

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_DateKey",
                table: "FactCustomerActivity",
                column: "DateKey");

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_LocationKey",
                table: "FactCustomerActivity",
                column: "LocationKey");

            migrationBuilder.CreateIndex(
                name: "IX_FactCustomerActivity_ProcessingRunId",
                table: "FactCustomerActivity",
                column: "ProcessingRunId");

            migrationBuilder.CreateIndex(
                name: "IX_LoadBatch_SourceSystemId_FileChecksum",
                table: "LoadBatch",
                columns: new[] { "SourceSystemId", "FileChecksum" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoadBatch_UploadedBy",
                table: "LoadBatch",
                column: "UploadedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingRun_BatchId_AttemptNo",
                table: "ProcessingRun",
                columns: new[] { "BatchId", "AttemptNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingRun_BatchId_SourceSystemId",
                table: "ProcessingRun",
                columns: new[] { "BatchId", "SourceSystemId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingRun_RuleSetVersionId_SourceSystemId",
                table: "ProcessingRun",
                columns: new[] { "RuleSetVersionId", "SourceSystemId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingRun_TriggeredBy",
                table: "ProcessingRun",
                column: "TriggeredBy");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMetric_ProcessingRunId_MetricName",
                table: "QualityMetric",
                columns: new[] { "ProcessingRunId", "MetricName" });

            migrationBuilder.CreateIndex(
                name: "IX_QualityMetric_StageRunId",
                table: "QualityMetric",
                column: "StageRunId");

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineFailure_CleaningRuleId_RuleSetVersionId",
                table: "QuarantineFailure",
                columns: new[] { "CleaningRuleId", "RuleSetVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineFailure_QuarantineItemId_RuleSetVersionId",
                table: "QuarantineFailure",
                columns: new[] { "QuarantineItemId", "RuleSetVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineFailure_StageRunId",
                table: "QuarantineFailure",
                column: "StageRunId");

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineItem_AssignedTo",
                table: "QuarantineItem",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineItem_CleanedRecordId",
                table: "QuarantineItem",
                column: "CleanedRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineItem_CleanedRecordId_RuleSetVersionId",
                table: "QuarantineItem",
                columns: new[] { "CleanedRecordId", "RuleSetVersionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineItem_ResolvedBy",
                table: "QuarantineItem",
                column: "ResolvedBy");

            migrationBuilder.CreateIndex(
                name: "IX_QuarantineItem_Status_CreatedAt",
                table: "QuarantineItem",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ReviewAction_ActionedBy",
                table: "ReviewAction",
                column: "ActionedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewAction_QuarantineFailureId_QuarantineItemId",
                table: "ReviewAction",
                columns: new[] { "QuarantineFailureId", "QuarantineItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReviewAction_QuarantineItemId_ActionedAt",
                table: "ReviewAction",
                columns: new[] { "QuarantineItemId", "ActionedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RuleApplication_CleanedRecordId_RuleSetVersionId",
                table: "RuleApplication",
                columns: new[] { "CleanedRecordId", "RuleSetVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_RuleApplication_CleaningRuleId_RuleSetVersionId",
                table: "RuleApplication",
                columns: new[] { "CleaningRuleId", "RuleSetVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_RuleSet_SourceSystemId_Name",
                table: "RuleSet",
                columns: new[] { "SourceSystemId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RuleSetVersion_ActivatedBy",
                table: "RuleSetVersion",
                column: "ActivatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RuleSetVersion_CreatedBy",
                table: "RuleSetVersion",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RuleSetVersion_RuleSetId",
                table: "RuleSetVersion",
                column: "RuleSetId");

            migrationBuilder.CreateIndex(
                name: "IX_RuleSetVersion_RuleSetId_SourceSystemId",
                table: "RuleSetVersion",
                columns: new[] { "RuleSetId", "SourceSystemId" });

            migrationBuilder.CreateIndex(
                name: "IX_RuleSetVersion_RuleSetId_VersionNumber",
                table: "RuleSetVersion",
                columns: new[] { "RuleSetId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SourceSystem_Name",
                table: "SourceSystem",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StagingRecord_BatchId_RowNumber",
                table: "StagingRecord",
                columns: new[] { "BatchId", "RowNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "CategoryMapping");

            migrationBuilder.DropTable(
                name: "FactCustomerActivity");

            migrationBuilder.DropTable(
                name: "QualityMetric");

            migrationBuilder.DropTable(
                name: "ReviewAction");

            migrationBuilder.DropTable(
                name: "RuleApplication");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "DimCustomer");

            migrationBuilder.DropTable(
                name: "DimDate");

            migrationBuilder.DropTable(
                name: "DimLocation");

            migrationBuilder.DropTable(
                name: "QuarantineFailure");

            migrationBuilder.DropTable(
                name: "BatchStageRun");

            migrationBuilder.DropTable(
                name: "CleaningRule");

            migrationBuilder.DropTable(
                name: "QuarantineItem");

            migrationBuilder.DropTable(
                name: "CleanedRecord");

            migrationBuilder.DropTable(
                name: "ProcessingRun");

            migrationBuilder.DropTable(
                name: "StagingRecord");

            migrationBuilder.DropTable(
                name: "RuleSetVersion");

            migrationBuilder.DropTable(
                name: "LoadBatch");

            migrationBuilder.DropTable(
                name: "RuleSet");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "SourceSystem");
        }
    }
}
