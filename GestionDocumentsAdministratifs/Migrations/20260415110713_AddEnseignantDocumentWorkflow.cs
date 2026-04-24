using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionDocuments.Migrations
{
    /// <inheritdoc />
    public partial class AddEnseignantDocumentWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Categories_CategorieId",
                table: "Documents");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropColumn(
                name: "UtilisateurId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "UtilisateurNom",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "DateModification",
                table: "Documents",
                newName: "DateTraitement");

            migrationBuilder.RenameColumn(
                name: "DateAjout",
                table: "Documents",
                newName: "DateDepot");

            migrationBuilder.RenameColumn(
                name: "CategorieId",
                table: "Documents",
                newName: "TypeDocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_Documents_CategorieId",
                table: "Documents",
                newName: "IX_Documents_TypeDocumentId");

            migrationBuilder.AddColumn<int>(
                name: "EnseignantId",
                table: "Documents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MotifRefus",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Statut",
                table: "Documents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Enseignants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Departement = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enseignants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enseignants_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Historiques",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Auteur = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Historiques", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Historiques_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TypesDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypesDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Lu = table.Column<bool>(type: "bit", nullable: false),
                    DateEnvoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EnseignantId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notifications_Enseignants_EnseignantId",
                        column: x => x.EnseignantId,
                        principalTable: "Enseignants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TypesDocuments",
                columns: new[] { "Id", "Description", "Libelle" },
                values: new object[,]
                {
                    { 1, "Document officiel d'emploi", "Attestation de travail" },
                    { 2, "Bulletin de salaire mensuel", "Fiche de paie" },
                    { 3, "Formulaire de demande de congé", "Demande de congé" },
                    { 4, "Rapport périodique d'activité", "Rapport d'activité" },
                    { 5, "Justificatif de formation", "Diplôme / Certificat" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Documents_EnseignantId",
                table: "Documents",
                column: "EnseignantId");

            migrationBuilder.CreateIndex(
                name: "IX_Enseignants_UserId",
                table: "Enseignants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Historiques_DocumentId",
                table: "Historiques",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_DocumentId",
                table: "Notifications",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_EnseignantId",
                table: "Notifications",
                column: "EnseignantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Enseignants_EnseignantId",
                table: "Documents",
                column: "EnseignantId",
                principalTable: "Enseignants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_TypesDocuments_TypeDocumentId",
                table: "Documents",
                column: "TypeDocumentId",
                principalTable: "TypesDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Enseignants_EnseignantId",
                table: "Documents");

            migrationBuilder.DropForeignKey(
                name: "FK_Documents_TypesDocuments_TypeDocumentId",
                table: "Documents");

            migrationBuilder.DropTable(
                name: "Historiques");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "TypesDocuments");

            migrationBuilder.DropTable(
                name: "Enseignants");

            migrationBuilder.DropIndex(
                name: "IX_Documents_EnseignantId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "EnseignantId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "MotifRefus",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "TypeDocumentId",
                table: "Documents",
                newName: "CategorieId");

            migrationBuilder.RenameColumn(
                name: "DateTraitement",
                table: "Documents",
                newName: "DateModification");

            migrationBuilder.RenameColumn(
                name: "DateDepot",
                table: "Documents",
                newName: "DateAjout");

            migrationBuilder.RenameIndex(
                name: "IX_Documents_TypeDocumentId",
                table: "Documents",
                newName: "IX_Documents_CategorieId");

            migrationBuilder.AddColumn<string>(
                name: "UtilisateurId",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UtilisateurNom",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Nom" },
                values: new object[,]
                {
                    { 1, "Contrats administratifs", "Contrats" },
                    { 2, "Factures et bons de commande", "Factures" },
                    { 3, "Rapports et comptes-rendus", "Rapports" },
                    { 4, "Courriers officiels", "Courriers" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Categories_CategorieId",
                table: "Documents",
                column: "CategorieId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
