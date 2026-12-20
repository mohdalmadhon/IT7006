using System;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves login sessions.
    /// </summary>
    public class SessionRepository : RepositoryBase, ISessionRepository
    {
        /// <summary>
        /// Saves a new session.
        /// </summary>
        public void Add(UserSession session)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }
            if (session.Id == Guid.Empty)
            {
                session.Id = Guid.NewGuid();
            }

            Execute("start the session", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO sessions (ID, user_id, token, expires_at) VALUES (@id, @user, @token, @expires)", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = session.Id;
                    command.Parameters.Add("@user", SqlDbType.UniqueIdentifier).Value = session.UserId;
                    command.Parameters.Add("@token", SqlDbType.VarChar, 255).Value = session.TokenHash;
                    command.Parameters.Add("@expires", SqlDbType.DateTime2).Value = session.ExpiresAtUtc;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Returns the session with the given token hash.
        /// </summary>
        public UserSession GetByTokenHash(string tokenHash)
        {
            if (string.IsNullOrEmpty(tokenHash))
            {
                return null;
            }

            return Query("check the saved session", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT ID, user_id, token, expires_at FROM sessions WHERE token = @token", connection))
                {
                    command.Parameters.Add("@token", SqlDbType.VarChar, 255).Value = tokenHash;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }
                        return new UserSession
                        {
                            Id = reader.GetGuid(0),
                            UserId = reader.GetGuid(1),
                            TokenHash = reader.GetString(2),
                            ExpiresAtUtc = DateTime.SpecifyKind(reader.GetDateTime(3), DateTimeKind.Utc)
                        };
                    }
                }
            });
        }

        /// <summary>
        /// Deletes one session.
        /// </summary>
        public void Delete(Guid sessionId)
        {
            Execute("end the session", connection =>
            {
                using (SqlCommand command = new SqlCommand("DELETE FROM sessions WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = sessionId;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Deletes a user's expired sessions.
        /// </summary>
        public void DeleteExpired(Guid userId)
        {
            Execute("clear old sessions", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "DELETE FROM sessions WHERE user_id = @user AND expires_at <= @now", connection))
                {
                    command.Parameters.Add("@user", SqlDbType.UniqueIdentifier).Value = userId;
                    command.Parameters.Add("@now", SqlDbType.DateTime2).Value = DateTime.UtcNow;
                    command.ExecuteNonQuery();
                }
            });
        }
    }
}
