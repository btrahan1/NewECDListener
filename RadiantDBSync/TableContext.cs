using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Reflection;

namespace RadiantSync
{
    public class TableContext<Table> where Table : TableModel, new()
    {
        public List<Table> tableList = new List<Table>();
        public string PostURL { get; set; }
        public string DBConnectionString { get; set; }

        public TableContext(string DBConnectionString)
        {
            
            this.PostURL = PostURL;
            this.DBConnectionString = DBConnectionString;
            GetOperators();
        }

        private void GetOperators()
        {

            string fieldsToSelect = "";
            string TableName = typeof(Table).Name;
            FieldInfo[] properties = typeof(Table).GetFields();
            for (int i = 0; i < properties.Length; i++)
            {
                if (i == properties.Length - 1)
                {
                    fieldsToSelect += properties[i].Name;
                }
                else {
                    fieldsToSelect += properties[i].Name + ",";
                }

            }

            string queryString = "SELECT " + fieldsToSelect + " FROM " + TableName;

            using (SqlConnection connection = new SqlConnection(DBConnectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                try
                {
                    while (reader.Read())
                    {
                        Table table = new Table();
                        foreach (FieldInfo property in properties)
                        {
                            var value = reader[property.Name.ToString()];
                            if (value == DBNull.Value)
                                table[property.Name] = null;
                            else
                                table[property.Name] = value;

                            //table[property.Name] = reader[property.Name.ToString()];
                        }
                        tableList.Add(table);
                    }
                }catch(Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    // Always call Close when done reading.
                    reader.Close();
                }
            }
        }

        public List<Table> GetItems()
        {
            return tableList;
        }
    }
}
