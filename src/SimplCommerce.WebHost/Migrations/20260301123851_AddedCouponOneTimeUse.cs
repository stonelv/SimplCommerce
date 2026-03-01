using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimplCommerce.WebHost.Migrations
{
    /// <inheritdoc />
    public partial class AddedCouponOneTimeUse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pricing_CartRuleUsage_UserId",
                table: "Pricing_CartRuleUsage");

            migrationBuilder.AddColumn<bool>(
                name: "IsOneTimeUse",
                table: "Pricing_Coupon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Pricing_CartRuleUsage_UserId_CouponId",
                table: "Pricing_CartRuleUsage",
                columns: new[] { "UserId", "CouponId" },
                unique: true,
                filter: "[CouponId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pricing_CartRuleUsage_UserId_CouponId",
                table: "Pricing_CartRuleUsage");

            migrationBuilder.DropColumn(
                name: "IsOneTimeUse",
                table: "Pricing_Coupon");

            migrationBuilder.CreateIndex(
                name: "IX_Pricing_CartRuleUsage_UserId",
                table: "Pricing_CartRuleUsage",
                column: "UserId");
        }
    }
}
