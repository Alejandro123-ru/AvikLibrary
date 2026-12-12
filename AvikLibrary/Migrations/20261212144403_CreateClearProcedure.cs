using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AvikLibrary.Migrations
{
    /// <inheritdoc />
    public partial class CreateClearProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Сначала удаляем (если существует) — отдельный вызов
            migrationBuilder.Sql(
                "DROP PROCEDURE IF EXISTS `ClearAllTables`;",
                suppressTransaction: true); // MySQL DDL неявно коммитится, лучше отключить транзакцию

            // 2. Затем создаём — без DELIMITER, весь CREATE идёт одним стейтментом
            migrationBuilder.Sql(
                @"CREATE PROCEDURE `ClearAllTables`()
            BEGIN
                DECLARE done INT DEFAULT 0;
                DECLARE tbl VARCHAR(255);
                DECLARE cur CURSOR FOR
                    SELECT table_name FROM information_schema.tables
                    WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE';
                DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = 1;

                SET FOREIGN_KEY_CHECKS = 0;
                OPEN cur;
                read_loop: LOOP
                    FETCH cur INTO tbl;
                    IF done THEN LEAVE read_loop; END IF;
                    SET @sql = CONCAT('TRUNCATE TABLE `', REPLACE(tbl,'`','``'), '`');
                    PREPARE st FROM @sql;
                    EXECUTE st;
                    DEALLOCATE PREPARE st;
                END LOOP;
                CLOSE cur;
                SET FOREIGN_KEY_CHECKS = 1;
            END;",
                suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `ClearAllTables`;", suppressTransaction: true);
        }
    }
}
