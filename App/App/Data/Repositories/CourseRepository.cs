using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.Models;

namespace App.Data.Repositories
{
    // Reads and saves courses, their requisites and their semester offerings
    public class CourseRepository : RepositoryBase, IRepository<Course>
    {
        private const string SelectCourses =
            @"SELECT c.ID, c.code, c.name, c.specialization, sp.name AS specialization_name
              FROM courses c
              LEFT JOIN specializations sp ON sp.ID = c.specialization";

        public Course GetById(Guid id)
        {
            return Query("load the course", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectCourses + " WHERE c.ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    List<Course> courses = ReadCourses(command);
                    LoadRequisites(connection, courses);
                    return courses.FirstOrDefault();
                }
            });
        }

        public List<Course> GetAll()
        {
            return Query("load the course catalog", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectCourses + " ORDER BY c.code", connection))
                {
                    List<Course> courses = ReadCourses(command);
                    LoadRequisites(connection, courses);
                    return courses;
                }
            });
        }

        public List<Course> GetCurriculum(Guid specializationId)
        {
            return Query("load the curriculum", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectCourses + " WHERE c.specialization IS NULL OR c.specialization = @specialization ORDER BY c.code", connection))
                {
                    command.Parameters.Add("@specialization", SqlDbType.UniqueIdentifier).Value = specializationId;
                    List<Course> courses = ReadCourses(command);
                    LoadRequisites(connection, courses);
                    return courses;
                }
            });
        }

        // Returns the courses offered in a semester
        public List<Course> GetOfferedCourses(Semester semester)
        {
            if (semester == null)
            {
                return new List<Course>();
            }

            return Query("load the offered courses", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectCourses + " JOIN course_offerings o ON o.course_id = c.ID WHERE o.semester_id = @semester ORDER BY c.code", connection))
                {
                    command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                    List<Course> courses = ReadCourses(command);
                    LoadRequisites(connection, courses);
                    return courses;
                }
            });
        }

        // Saves a new course
        public void Add(Course item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the course", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO courses (ID, code, name, specialization) VALUES (@id, @code, @name, @specialization)", connection))
                {
                    AddCourseParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void Update(Course item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("update the course", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "UPDATE courses SET code = @code, name = @name, specialization = @specialization WHERE ID = @id", connection))
                {
                    AddCourseParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void Delete(Guid id)
        {
            Execute("delete the course", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand command = new SqlCommand(
                    @"DELETE FROM course_prerequisite WHERE course_id = @id OR prereq_course_id = @id;
                      DELETE FROM course_offerings WHERE course_id = @id;
                      DELETE FROM courses WHERE ID = @id;", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
            });
        }

        // Saves a new requisite for a course
        public void AddRequisite(Course course, CourseRequisite requisite)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (requisite == null || requisite.RequiredCourse == null)
            {
                throw new ArgumentNullException(nameof(requisite));
            }

            Execute("add the requisite", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO course_prerequisite (course_id, prereq_course_id, type) VALUES (@course, @required, @type)", connection))
                {
                    command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = course.Id;
                    command.Parameters.Add("@required", SqlDbType.UniqueIdentifier).Value = requisite.RequiredCourse.Id;
                    command.Parameters.Add("@type", SqlDbType.VarChar, 3).Value = requisite.Type == RequisiteType.Corequisite ? "CO" : "PRE";
                    command.ExecuteNonQuery();
                }
            });
        }

        // Replaces all of a course's requisites in one transaction
        public void ReplaceRequisites(Course course, IEnumerable<CourseRequisite> requisites)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            List<CourseRequisite> list = (requisites ?? Enumerable.Empty<CourseRequisite>())
                .Where(r => r != null && r.RequiredCourse != null)
                .ToList();

            Execute("save the requisite rules", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM course_prerequisite WHERE course_id = @course", connection, transaction))
                    {
                        command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = course.Id;
                        command.ExecuteNonQuery();
                    }

                    foreach (CourseRequisite requisite in list)
                    {
                        using (SqlCommand command = new SqlCommand(
                            "INSERT INTO course_prerequisite (course_id, prereq_course_id, type) VALUES (@course, @required, @type)",
                            connection, transaction))
                        {
                            command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = course.Id;
                            command.Parameters.Add("@required", SqlDbType.UniqueIdentifier).Value = requisite.RequiredCourse.Id;
                            command.Parameters.Add("@type", SqlDbType.VarChar, 3).Value =
                                requisite.Type == RequisiteType.Corequisite ? "CO" : "PRE";
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            });

            course.Requisites.Clear();
            course.Requisites.AddRange(list);
        }

        // Replaces all of a semester's offerings in one transaction
        public void ReplaceOfferings(Semester semester, IEnumerable<Course> courses)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }
            List<Guid> ids = (courses ?? Enumerable.Empty<Course>()).Select(c => c.Id).Distinct().ToList();

            Execute("save the course offerings", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM course_offerings WHERE semester_id = @semester", connection, transaction))
                    {
                        command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                        command.ExecuteNonQuery();
                    }

                    foreach (Guid id in ids)
                    {
                        using (SqlCommand command = new SqlCommand(
                            "INSERT INTO course_offerings (course_id, semester_id) VALUES (@course, @semester)", connection, transaction))
                        {
                            command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = id;
                            command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            });
        }

        // Offers a course in a semester
        public void AddOffering(Course course, Semester semester)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            Execute("add the course offering", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    @"IF NOT EXISTS (SELECT 1 FROM course_offerings WHERE course_id = @course AND semester_id = @semester)
                          INSERT INTO course_offerings (course_id, semester_id) VALUES (@course, @semester)", connection))
                {
                    command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = course.Id;
                    command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                    command.ExecuteNonQuery();
                }
            });
        }

        internal static Course MapCourse(SqlDataReader reader, string idColumn, string codeColumn, string nameColumn, string specializationColumn)
        {
            return new Course
            {
                Id = reader.ReadGuid(idColumn),
                Code = reader.ReadString(codeColumn),
                Name = reader.ReadString(nameColumn),
                SpecializationId = reader.ReadNullableGuid(specializationColumn)
            };
        }

        // Reads courses from a command's results
        private static List<Course> ReadCourses(SqlCommand command)
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Course course = MapCourse(reader, "ID", "code", "name", "specialization");
                    if (course.SpecializationId != null)
                    {
                        course.Specialization = new Specialization
                        {
                            Id = course.SpecializationId.Value,
                            Name = reader.ReadString("specialization_name")
                        };
                    }
                    courses.Add(course);
                }
            }
            return courses;
        }

        // Loads the requisites for each course
        private static void LoadRequisites(SqlConnection connection, List<Course> courses)
        {
            if (courses.Count == 0)
            {
                return;
            }

            Dictionary<Guid, Course> byId = courses.GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First());
            using (SqlCommand command = new SqlCommand(
                @"SELECT p.course_id, p.type, r.ID AS required_id, r.code AS required_code, r.name AS required_name,
                         r.specialization AS required_specialization
                  FROM course_prerequisite p
                  JOIN courses r ON r.ID = p.prereq_course_id", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Course owner;
                    if (!byId.TryGetValue(reader.ReadGuid("course_id"), out owner))
                    {
                        continue;
                    }
                    owner.Requisites.Add(new CourseRequisite
                    {
                        RequiredCourse = MapCourse(reader, "required_id", "required_code", "required_name", "required_specialization"),
                        Type = reader.ReadString("type") == "CO" ? RequisiteType.Corequisite : RequisiteType.Prerequisite
                    });
                }
            }
        }

        private static void AddCourseParameters(SqlCommand command, Course course)
        {
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = course.Id;
            command.Parameters.Add("@code", SqlDbType.VarChar, 10).Value = course.Code;
            command.Parameters.Add("@name", SqlDbType.VarChar, 45).Value = course.Name;
            command.Parameters.Add("@specialization", SqlDbType.UniqueIdentifier).Value =
                course.SpecializationId.HasValue ? (object)course.SpecializationId.Value : DBNull.Value;
        }
    }
}
