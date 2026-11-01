using CodeScope.Analyzer.Services;

namespace CodeScope.Tests.Analyzer
{
    public class CodeAnalyzerTests
    {
        private readonly CodeAnalyzer analyzer = new();

        [Fact]
        public void Analyze_ShouldReturnOneClass_WhenSourceContainsOneClass()
        {
            // Arrange
            string sourceCode = """
            public class Student
            {
            }
            """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(1, result.TotalClasses);
        }

        [Fact]
        public void Analyze_ShouldReturnTwoMethods_WhenClassContainsTwoMethods()
        {
            // Arrange
            string sourceCode = """
        public class StudentService
        {
            public void AddStudent()
            {
            }

            public int GetStudentCount()
            {
                return 10;
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(2, result.TotalMethods);
        }
        [Fact]
        public void Analyze_ShouldReturnCorrectReturnTypes_WhenClassContainsMethods()
        {
            // Arrange
            string sourceCode = """
        public class StudentService
        {
            public void AddStudent()
            {
            }

            public int GetStudentCount()
            {
                return 10;
            }

            public string GetStudentName()
            {
                return "Alex";
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal("void", result.Classes.First().Methods.First().ReturnType);

            Assert.Equal("int", result.Classes.First().Methods.ElementAt(1).ReturnType);

            Assert.Equal("string", result.Classes.First().Methods.ElementAt(2).ReturnType);
        }
        [Fact]
        public void Analyze_ShouldReturnEmptyClasses_WhenSourceCodeIsEmpty()
        {
            // Arrange
            string sourceCode = string.Empty;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.Classes);
            Assert.Equal(0, result.TotalClasses);
            Assert.Equal(0, result.TotalMethods);
        }

        [Fact]
        public void Analyze_ShouldDetectFileScopedNamespace()
        {
            string sourceCode = """
        namespace Academix.Services;

        public class SubjectService
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal("Academix.Services", result.Classes.First().Namespace);
        }

        [Fact]
        public void Analyze_ShouldDetectBlockScopedNamespace()
        {
            string sourceCode = """
        namespace Academix.Services
        {
            public class SubjectService
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal("Academix.Services", result.Classes.First().Namespace);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyNamespace_WhenClassHasNoNamespace()
        {
            string sourceCode = """
        public class Student
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal(string.Empty, result.Classes.First().Namespace);
        }

        [Fact]
        public void Analyze_ShouldDetectInterface()
        {
            string sourceCode = """
        public interface IStudentService
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Single(result.Interfaces);
            Assert.Equal("IStudentService", result.Interfaces.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceNamespace()
        {
            string sourceCode = """
        namespace Academix.Services;

        public interface IStudentService
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal(
                "Academix.Services",
                result.Interfaces.First().Namespace);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceMethods()
        {
            string sourceCode = """
        public interface IStudentService
        {
            void Create();
            void Delete();
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal(2, result.Interfaces.First().Methods.Count());
        }

        [Fact]
        public void Analyze_ShouldCountMethodsFromClassesAndInterfaces()
        {
            string sourceCode = """
        public class Student
        {
            public void Save() { }
        }

        public interface IStudentService
        {
            void Create();
            void Delete();
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal(3, result.TotalMethods);
        }

        [Fact]
        public void Analyze_ShouldDetectClassInheritance()
        {
            string sourceCode = """
        public class Animal
        {
        }

        public class Dog : Animal
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var relationship = Assert.Single(result.Relationships);

            Assert.Equal("Dog", relationship.SourceType);
            Assert.Equal("Animal", relationship.TargetType);
            Assert.Equal("Inheritance", relationship.RelationshipType);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceImplementation()
        {
            string sourceCode = """
        public interface IRepository
        {
            void Save();
        }

        public class StudentRepository : IRepository
        {
            public void Save()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var relationship = Assert.Single(result.Relationships);

            Assert.Equal("StudentRepository", relationship.SourceType);
            Assert.Equal("IRepository", relationship.TargetType);
            Assert.Equal("Implementation", relationship.RelationshipType);
        }

        [Fact]
        public void Analyze_ShouldDetectMultipleRelationships()
        {
            string sourceCode = """
        public interface IRepository
        {
        }

        public class BaseRepository
        {
        }

        public class StudentRepository : BaseRepository, IRepository
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Equal(2, result.Relationships.Count());

            Assert.Contains(result.Relationships, r =>
                r.TargetType == "BaseRepository" &&
                r.RelationshipType == "Inheritance");

            Assert.Contains(result.Relationships, r =>
                r.TargetType == "IRepository" &&
                r.RelationshipType == "Implementation");
        }

        [Fact]
        public void Analyze_ShouldReturnNoRelationships_WhenClassHasNoBaseTypes()
        {
            string sourceCode = """
        public class Student
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Empty(result.Relationships);
        }

        [Fact]
        public void Analyze_ShouldDetectClassFullName()
        {
            string sourceCode = """
        namespace Academix.Services;

        public class StudentService
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var studentService = result.Classes.First();

            Assert.Equal(
                "Academix.Services.StudentService",
                studentService.FullName);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceFullName()
        {
            string sourceCode = """
        namespace Academix.Services;

        public interface IStudentService
        {
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var studentService = result.Interfaces.First();

            Assert.Equal(
                "Academix.Services.IStudentService",
                studentService.FullName);
        }

        [Fact]
        public void Analyze_ShouldDetectFullyQualifiedRelationshipNames()
        {
            string sourceCode = """
        namespace Academix.Data
        {
            public interface IRepository
            {
            }

            public class StudentRepository : IRepository
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var relationship = Assert.Single(result.Relationships);

            Assert.Equal(
                "Academix.Data.StudentRepository",
                relationship.SourceType);

            Assert.Equal(
                "Academix.Data.IRepository",
                relationship.TargetType);

            Assert.Equal(
                "Implementation",
                relationship.RelationshipType);
        }

        [Fact]
        public void Analyze_ShouldDetectSemanticReturnTypes()
        {
            string sourceCode = """
        public class StudentService
        {
            public int GetAge()
            {
                return 18;
            }

            public string GetName()
            {
                return "Alex";
            }

            public void Save()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var methods = result.Classes.First().Methods.ToList();

            Assert.Equal("int", methods[0].ReturnType);
            Assert.Equal("string", methods[1].ReturnType);
            Assert.Equal("void", methods[2].ReturnType);
        }

        [Fact]
        public void Analyze_ShouldDetectFullyQualifiedReturnType()
        {
            string sourceCode = """
        namespace Academix.Models
        {
            public class Student
            {
            }
        }

        namespace Academix.Services
        {
            public class StudentService
            {
                public Academix.Models.Student GetStudent()
                {
                    return new Academix.Models.Student();
                }
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var studentService = result.Classes
                .First(c => c.Name == "StudentService");

            var method = studentService.Methods.First();

            Assert.Equal(
                "Academix.Models.Student",
                method.ReturnType);
        }

        [Fact]
        public void Analyze_ShouldDetectMethodParameters()
        {
            string sourceCode = """
        public class StudentService
        {
            public void CreateStudent(string name, int age)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var method = result.Classes.First().Methods.First();

            Assert.Equal(2, method.Parameters.Count());

            Assert.Equal("name", method.Parameters.ElementAt(0).Name);
            Assert.Equal("string", method.Parameters.ElementAt(0).Type);

            Assert.Equal("age", method.Parameters.ElementAt(1).Name);
            Assert.Equal("int", method.Parameters.ElementAt(1).Type);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyParameters_WhenMethodHasNoParameters()
        {
            string sourceCode = """
        public class StudentService
        {
            public void Save()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var method = result.Classes.First().Methods.First();

            Assert.Empty(method.Parameters);
        }

        [Fact]
        public void Analyze_ShouldDetectFullyQualifiedParameterType()
        {
            string sourceCode = """
        namespace Academix.Models
        {
            public class Student
            {
            }
        }

        namespace Academix.Services
        {
            public class StudentService
            {
                public void Create(Academix.Models.Student student)
                {
                }
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var method = result.Classes
                .First(c => c.Name == "StudentService")
                .Methods.First();

            Assert.Equal(
                "Academix.Models.Student",
                method.Parameters.First().Type);
        }
    }
}
