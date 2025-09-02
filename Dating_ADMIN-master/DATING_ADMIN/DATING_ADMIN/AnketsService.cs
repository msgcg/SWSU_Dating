using DATING_Dating;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Xamarin.Forms;
namespace DATING_Dating
{
    public class AnketsService
    {
        // ������ ����������� � SQL Server
        private readonly string connectionString = "Server=sql.bsite.net\\MSSQL2016;Database=maxdfsfs_DATING;User Id=maxdfsfs_DATING;Password=datins@!A3";

        // ����� ��� �������� ������ �� ������� ANKETS �� id
        public async Task DeleteAnketAsync(int id)
        {
            // ������� ����������� � SQL Server
            using (var connection = new SqlConnection(connectionString))
            {
                // ��������� �����������
                await connection.OpenAsync();

                // ������� ������� ��� ���������� ������� � ���������� @id
                using (var command = new SqlCommand("DELETE FROM ANKETS WHERE id = @id", connection))
                {
                    // ��������� �������� @id � ������������� ��� ��������
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    // ��������� ������
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}

