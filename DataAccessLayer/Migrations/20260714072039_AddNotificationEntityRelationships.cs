using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationEntityRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_notifications_availabilityid",
                table: "notifications",
                column: "availabilityid");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_bookingid",
                table: "notifications",
                column: "bookingid");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_lessonid",
                table: "notifications",
                column: "lessonid");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_materialid",
                table: "notifications",
                column: "materialid");

            migrationBuilder.CreateIndex(
                name: "ix_notifications_paymentid",
                table: "notifications",
                column: "paymentid");

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_availabilities_availabilityid",
                table: "notifications",
                column: "availabilityid",
                principalTable: "availabilities",
                principalColumn: "availabilityid",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_bookings_bookingid",
                table: "notifications",
                column: "bookingid",
                principalTable: "bookings",
                principalColumn: "bookingid",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_lessons_lessonid",
                table: "notifications",
                column: "lessonid",
                principalTable: "lessons",
                principalColumn: "lessonid",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_materials_materialid",
                table: "notifications",
                column: "materialid",
                principalTable: "materials",
                principalColumn: "materialid",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_notifications_payments_paymentid",
                table: "notifications",
                column: "paymentid",
                principalTable: "payments",
                principalColumn: "paymentid",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_notifications_availabilities_availabilityid",
                table: "notifications");

            migrationBuilder.DropForeignKey(
                name: "fk_notifications_bookings_bookingid",
                table: "notifications");

            migrationBuilder.DropForeignKey(
                name: "fk_notifications_lessons_lessonid",
                table: "notifications");

            migrationBuilder.DropForeignKey(
                name: "fk_notifications_materials_materialid",
                table: "notifications");

            migrationBuilder.DropForeignKey(
                name: "fk_notifications_payments_paymentid",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notifications_availabilityid",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notifications_bookingid",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notifications_lessonid",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notifications_materialid",
                table: "notifications");

            migrationBuilder.DropIndex(
                name: "ix_notifications_paymentid",
                table: "notifications");
        }
    }
}
