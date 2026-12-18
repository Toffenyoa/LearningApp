using LearningApp.Backend.Domain;
using MySqlConnector;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Transactions;
using System.Xml.Linq;
using static LearningApp.Backend.Infrastructure.DatabaseClient;

// ADO.NET: .NET Standard data access API for leaning purposes

/*public Dictionary<String, String> ConnectionParamsDict = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase)
{
    ["server"] = "",
    ["port"] = "",
    ["database"] = "",
    ["uid"] = "",
    ["password"] = "",
};*/

/* Column metadata
 * Method / Property    Returns                     Purpose
 * FieldCount	        int	                        Number of columns
 * GetName(i)	        string	                    Column heading
 * GetFieldType(i)	    Type	                    Corresponding C# data type
 * GetDataTypeName(i)	string	                    Database data type name
 * GetOrdinal(name)	    int	                        Column index by name
 * GetColumnSchema()	Collection of DbColumn      Detailed column metadata
 * GetSchemaTable()	    DataTable	                Metadata represented as a table
 * 
 * Column Properties
 * Property	        Meaning
 * ColumnName	    Result column name
 * ColumnOrdinal	Column position
 * ColumnSize	    Column size
 * DataType	        C# data type
 * DataTypeName     Database data type name
 * AllowDBNull	    Whether NULL is permitted
 * IsKey	        Whether the column belongs to a key
 * BaseTableName	Originating table
 * BaseColumnName	Original column name
*/
namespace LearningApp.Backend.Infrastructure
{
    public class DatabaseClient
    {
        public enum Operation {GetID,DbRead,Insert,Validate,Transaction,Account,TransactionError,AccountError};
        bool serverOnly = false;
        public struct ConnParams
        {
            public string server { get; set; }
            public string port { get; set; }
            public string database { get; set; }
            public string uid { get; set; }
            public string password { get; set; }            
        }      

        private struct TransactionItems
        {
            public MySqlConnection connection { get; set; }
            public MySqlTransaction transaction { get; set; }    
        }
        public ConnParams ConnectionParams;

        //Trying someday: MySqlConnectionStringBuilder
        public String connectionString => $"Server={ConnectionParams.server};" +
                                          $"Port={ConnectionParams.port};" +
                                          (serverOnly ? "" : $"Database={ConnectionParams.database};") +                                   
                                          $"UID={ConnectionParams.uid};" +
                                          $"Password={ConnectionParams.password}";

        public async Task<MySqlConnection> ConnectAsync()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            try
            {
                await connection.OpenAsync();
                return connection;
            }
            catch (Exception ex)
            {
                await connection.DisposeAsync();
                throw;
            }            
        }

        public DatabaseClient(bool sOnly=false)
        {
            serverOnly = sOnly;
        }

        public delegate void OnStatusMessagePublishedHanlder(Operation operation, IDbEntry? entry=null, int? id=null, String message ="");
        public event OnStatusMessagePublishedHanlder? OnStatusMessagePublished;

        private Task<int?> GetCategoryIdAsync(Category category, TransactionItems transactionItems)
        {
            return GetEntryIDAsync(category, transactionItems,
                "SELECT ID FROM categories WHERE name = @name;",
                command => command.Parameters.AddWithValue("@name", category.Caption)
            );
        }

        private Task<int> InsertCategoryAsync(Category category, TransactionItems transactionItems)
        {
            return InsertEntryAsync(category, transactionItems,
                "INSERT INTO categories (Name) VALUES (@name);",
                command => command.Parameters.AddWithValue("@name", category.Caption)
            );
        }

        private async Task<int> GetOrCreateCategoryAsync(Category category, TransactionItems transactionItems)
        {
            category.ID = await GetCategoryIdAsync(category, transactionItems) ?? await InsertCategoryAsync(category, transactionItems);
            return category.ID;
        }
        ////////////////////////////////////////////////////////////////////////////////////
        private Task<int?> GetQuestionIdAsync(Question question, TransactionItems transactionItems)
        {
            return GetEntryIDAsync(question, transactionItems,
                "SELECT ID FROM questions WHERE Question_Text = @caption AND Category_ID = @category_id;",
                command =>
                {
                    command.Parameters.AddWithValue("@caption", question.Caption);
                    command.Parameters.AddWithValue("@category_id", question.Category.ID);
                }
            );
        }

        private Task<int> InsertQuestionAsync(Question question, TransactionItems transactionItems)
        {
            return InsertEntryAsync(question, transactionItems,
                "INSERT INTO questions (Question_Text,Category_ID) VALUES (@caption,@category_id);",
                command =>
                {
                    command.Parameters.AddWithValue("@caption", question.Caption);
                    command.Parameters.AddWithValue("@category_id", question.Category?.ID);
                }
            );
        }

        private async Task<int> GetOrCreateQuestionAsync(Question question, TransactionItems transactionItems)
        {
            question.ID = await GetQuestionIdAsync(question, transactionItems) ?? await InsertQuestionAsync(question, transactionItems);
            return question.ID;
        }
        ////////////////////////////////////////////////////////////////////////////////////
        private Task<int?> GetAnswerIdAsync(Answer answer, TransactionItems transactionItems)
        {
            return GetEntryIDAsync(answer, transactionItems,
                "SELECT ID FROM answers WHERE Answer_Text = @caption AND Question_ID = @question_id;",
                command =>
                {
                    command.Parameters.AddWithValue("@caption", answer.Caption);
                    command.Parameters.AddWithValue("@question_id", answer.Question_ID);
                }
            );
        }

        private Task<int> InsertAnswerAsync(Answer answer, TransactionItems transactionItems)
        {
            
            return InsertEntryAsync(answer, transactionItems,
                "INSERT INTO answers (Answer_Text,Question_ID,Answer_Value) VALUES(@caption, @question_id,@isCorrect);",
                command =>
                {
                    command.Parameters.AddWithValue("@caption", answer.Caption);
                    command.Parameters.AddWithValue("@question_id",answer.Question_ID);
                    command.Parameters.AddWithValue("@isCorrect", answer.IsCorrect);
                }
            );
        }

        private async Task<int> GetOrCreateAnswerAsync(Answer answer, TransactionItems transactionItems)
        {
            answer.ID = await GetAnswerIdAsync(answer, transactionItems) ?? await InsertAnswerAsync(answer, transactionItems);
            return answer.ID;
        }
        ////////////////////////////////////////////////////////////////////////////////////
        private async Task<int> InsertEntryAsync(IDbEntry entry, TransactionItems transactionItems, String sqlString,Action<MySqlCommand> bindParamenters)
        {
            
            OnStatusMessagePublished?.Invoke(Operation.Validate, entry);
            if (!entry.IsValidEntry)
            {

                throw new ArgumentException($"Invalid {entry}: {entry.Caption}");
            }

            //await using MySqlConnection connection = await ConnectAsync();            
            //using MySqlCommand command = new MySqlCommand(sqlString, connection);
            using MySqlCommand command = new MySqlCommand(sqlString, transactionItems.connection);
            bindParamenters(command);

            command.Transaction = transactionItems.transaction;
            await command.ExecuteNonQueryAsync(); // Returns number of affected rows
            OnStatusMessagePublished?.Invoke(Operation.Insert, entry);

            //checked throws if size contraints are violated
            //only using int in the db so no long needed                       
            return checked((int)command.LastInsertedId); // Returns LastInserted ID from Maria's response packet
        }

        private async Task<int?> GetEntryIDAsync(IDbEntry entry, TransactionItems transactionItems, String sqlString, Action<MySqlCommand> bindParamenters)
        {
            //await using MySqlConnection connection = await ConnectAsync();          
            //using MySqlCommand command = new MySqlCommand(sqlString, connection);
            using MySqlCommand command = new MySqlCommand(sqlString, transactionItems.connection);
            bindParamenters(command);
            
            command.Transaction = transactionItems.transaction;
            await using MySqlDataReader reader = await command.ExecuteReaderAsync(); // Reader has no public constructor

            int? result = await reader.ReadAsync() ? reader.GetInt32(0) : null;
            OnStatusMessagePublished?.Invoke(Operation.GetID, entry, result);           

            return result;
        }

        public async Task<Question> InsertQuestionModelAsync(Question question)
        {
            //creating referencable items to pass to the struct so auto disposal is possible
            await using MySqlConnection connection = await ConnectAsync();
            await using MySqlTransaction transaction = await connection.BeginTransactionAsync();
            OnStatusMessagePublished?.Invoke(Operation.Transaction, question, message: $"Attempting to insert {question}");

            TransactionItems transactionItems = new();
            transactionItems.connection = connection;
            transactionItems.transaction = transaction;

            try
            {
                
                await GetOrCreateCategoryAsync(question.Category, transactionItems);
                await GetOrCreateQuestionAsync(question, transactionItems);

                foreach (Answer answer in question.Answers)
                {
                    answer.Question_ID = question.ID;
                    await GetOrCreateAnswerAsync(answer, transactionItems);
                }

                await transactionItems.transaction.CommitAsync();
                OnStatusMessagePublished?.Invoke(Operation.Transaction, question, message: $"Question inserted successfully");
            }
            catch (Exception ex)
            {
                await transactionItems.transaction.RollbackAsync();
                OnStatusMessagePublished?.Invoke(Operation.TransactionError, question, message: $"Failed to insert question: {ex.Message}");
                throw new ArgumentException($"Failed to insert question: {ex.Message}");
            }
            return question;
        }

        public async Task<int?> InsertUserAsync(UserCtrls.User user)
        {
            await using MySqlConnection connection = await ConnectAsync();
            await using MySqlCommand command = new MySqlCommand("SELECT ID FROM users WHERE EMail = @email AND Name = @name;", connection);
           
            command.Parameters.AddWithValue("@email",user.EMail);
            command.Parameters.AddWithValue("@name", user.Name);
            command.Parameters.AddWithValue("@hash", user.PasswordHash);
            int? id = checked((int?)(await command.ExecuteScalarAsync()));
                        
            if (id == null)
            {
                OnStatusMessagePublished?.Invoke(Operation.Account,null,null,$"Attempting to register User: {user.EMail}");                
                try
                {
                    command.CommandText = "INSERT INTO users (Name,Email,PWD_Hash) " +
                                                     "VALUES (@name,@email,@hash);";                    
                    await command.ExecuteNonQueryAsync();
                    
                }
                catch (Exception ex)
                {
                    OnStatusMessagePublished?.Invoke(Operation.AccountError, null, null, $"Failed: {ex.Message}");
                    throw;
                }
            }
            else
            {
                OnStatusMessagePublished?.Invoke(Operation.AccountError, null, null, $"User: {user.EMail} already exists at ID: {id}");
                return null;
            }
            
            id = checked((int)command.LastInsertedId);
            OnStatusMessagePublished?.Invoke(Operation.Account, null, null, $"Success: Inserted at ID {id}");

            return id;
        }

        public async Task<UserCtrls.User?> FetchUserAsync(UserCtrls.User user)
        {
            await using MySqlConnection connection = await ConnectAsync();
            using MySqlCommand command = new("SELECT ID, PWD_Hash FROM users WHERE EMail = @email AND Name = @name;", connection);
            command.Parameters.AddWithValue("@email", user.EMail);
            command.Parameters.AddWithValue("@name", user.Name);
            using MySqlDataReader reader = command.ExecuteReader();

            OnStatusMessagePublished?.Invoke(Operation.Account, message: $"Attempting to fetch user: {user.EMail}/{user.Name}");
            if (await reader.ReadAsync())
            { 
                user.Id = reader.GetInt32("ID");
                user.PasswordHash = reader.GetString("PWD_Hash") ?? "";

                OnStatusMessagePublished?.Invoke(Operation.Account, message: $"User: {user.EMail}/{user.Name} fetched at ID: {user.Id}");
                return user;
            }

            OnStatusMessagePublished?.Invoke(Operation.AccountError, message: $"User not found.");
            return null;
        }

        // Reading Frontend ready Questionitems from the Database
        public async Task<List<Question>> QuestionFromDatabase()
        {
            //QuestionID - Question_Text - CategoryID - Category_Text - AnswerID - Answer_Text - Answer_Value
            Dictionary<int, Question> result = new ();

            String sqlString = """
                SELECT q.ID AS `QuestionID`,
                    q.Question_Text,
                	c.ID AS `CategoryID`,
                	c.`Name` AS Category_Text,
                	a.ID AS `AnswerID`,
                	a.Answer_Text,
                    a.Answer_Value
                FROM questions q
                JOIN answers a ON a.Question_ID = q.ID 
                JOIN categories c ON q.Category_ID = c.ID;
                """;
            //ORDER BY q.ID, a.ID;

            OnStatusMessagePublished?.Invoke(Operation.DbRead, id: 0, message: $"Attempting to fetch questions from Database");
            try
            {
                await using MySqlConnection connection = await ConnectAsync();
                using MySqlCommand command = new MySqlCommand(sqlString, connection);
                await using MySqlDataReader reader = await command.ExecuteReaderAsync();
                int rowCount = 0;

                if (reader.FieldCount < 7) throw new ArgumentException($"Row missing elements, count: {reader.FieldCount}");

                while (await reader.ReadAsync())
                {
                    OnStatusMessagePublished?.Invoke(Operation.DbRead, id: 0, message: $"Reading row {++rowCount}");
                    if (!(result.TryGetValue(reader.GetInt32("QuestionID"), out Question? question)))
                    {
                        question = new()
                        {
                            ID = reader.GetInt32("QuestionID"),
                            Caption = reader.GetString("Question_Text"),
                            Category = new(
                                reader.GetInt32("CategoryID"),
                                reader.GetString("Category_Text")
                            ),
                            Answers = new()
                        };
                        result.Add(question.ID, question);
                    }

                    question.Answers.Add(new Answer()
                    {
                        ID = reader.GetInt32("AnswerID"),
                        Caption = reader.GetString("Answer_Text"),
                        IsCorrect = reader.GetBoolean("Answer_Value"),
                        Question_ID = question.ID
                    });
                    OnStatusMessagePublished?.Invoke(Operation.DbRead, id: 0, 
                        message: $"Question: {question.ID}: {question.Caption}");
                    OnStatusMessagePublished?.Invoke(Operation.DbRead, id: 0,
                        message: $"Answer: {reader.GetInt32("AnswerID")}: {reader.GetString("Answer_Text")} -> {reader.GetBoolean("Answer_Value")}");
                }
            }
            catch (Exception ex)
            {
                OnStatusMessagePublished?.Invoke(Operation.DbRead, message: $"Fetching error: {ex.Message}");
                throw;
            }

            foreach (int i in result.Keys)
            {
                if (result[i].IsValidEntry == false)
                {
                    OnStatusMessagePublished?.Invoke(Operation.Validate, result[i], message: $"{result[i].Caption}: ");
                    result.Remove(i);
                }
            }

            return result.Values.ToList();
        }
    }
}