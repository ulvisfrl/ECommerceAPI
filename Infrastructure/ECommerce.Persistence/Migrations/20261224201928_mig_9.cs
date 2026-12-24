using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SubscriptionPlanId",
                table: "CartItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_SubscriptionPlanId",
                table: "CartItems",
                column: "SubscriptionPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_SubscriptionPlans_SubscriptionPlanId",
                table: "CartItems",
                column: "SubscriptionPlanId",
                principalTable: "SubscriptionPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_SubscriptionPlans_SubscriptionPlanId",
                table: "CartItems");

            migrationBuilder.DropIndex(
                name: "IX_CartItems_SubscriptionPlanId",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "SubscriptionPlanId",
                table: "CartItems");
        }
    }
}
