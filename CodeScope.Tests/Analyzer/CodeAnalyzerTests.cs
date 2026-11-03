using CodeScope.Analyzer.Models;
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

        [Fact]
        public void Analyze_ShouldDetectClassProperties()
        {
            string sourceCode = """
        public class Student
        {
            public int Id { get; set; }

            public string Name { get; set; }

            private DateTime BirthDate { get; set; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var properties = result.Classes.First().Properties.ToList();

            Assert.Equal(3, properties.Count);

            Assert.Equal("Id", properties[0].Name);
            Assert.Equal("int", properties[0].Type);
            Assert.Equal("public", properties[0].Accessibility);

            Assert.Equal("Name", properties[1].Name);
            Assert.Equal("string", properties[1].Type);

            Assert.Equal("BirthDate", properties[2].Name);
            Assert.Equal("private", properties[2].Accessibility);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceProperties()
        {
            string sourceCode = """
        public interface IStudent
        {
            int Id { get; set; }

            string Name { get; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var properties = result.Interfaces.First().Properties.ToList();

            Assert.Equal(2, properties.Count);

            Assert.Equal("Id", properties[0].Name);
            Assert.Equal("int", properties[0].Type);

            Assert.Equal("Name", properties[1].Name);
            Assert.Equal("string", properties[1].Type);

            Assert.Equal("public", properties[0].Accessibility);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyProperties_WhenClassHasNoProperties()
        {
            string sourceCode = """
        public class Student
        {
            public void Study()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Empty(result.Classes.First().Properties);
        }

        [Fact]
        public void Analyze_ShouldDetectClassFields()
        {
            string sourceCode = """
        public class Student
        {
            private int id;
            public string name;
            protected DateTime createdAt;
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var fields = result.Classes.First().Fields.ToList();

            Assert.Equal(3, fields.Count);

            Assert.Equal("id", fields[0].Name);
            Assert.Equal("int", fields[0].Type);
            Assert.Equal("private", fields[0].Accessibility);

            Assert.Equal("name", fields[1].Name);
            Assert.Equal("string", fields[1].Type);
            Assert.Equal("public", fields[1].Accessibility);

            Assert.Equal("createdAt", fields[2].Name);
            Assert.Equal("DateTime", fields[2].Type);
            Assert.Equal("protected", fields[2].Accessibility);
        }

        [Fact]
        public void Analyze_ShouldDetectMultipleFieldsInSingleDeclaration()
        {
            string sourceCode = """
        public class Student
        {
            private int age, grade, score;
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var fields = result.Classes.First().Fields.ToList();

            Assert.Equal(3, fields.Count);

            Assert.Contains(fields, f => f.Name == "age");
            Assert.Contains(fields, f => f.Name == "grade");
            Assert.Contains(fields, f => f.Name == "score");
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyFields_WhenClassHasNoFields()
        {
            string sourceCode = """
        public class Student
        {
            public void Study()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Empty(result.Classes.First().Fields);
        }

        [Fact]
        public void Analyze_ShouldDetectConstructors()
        {
            string sourceCode = """
        public class Student
        {
            public Student()
            {
            }

            private Student(string name)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var constructors = result.Classes.First().Constructors.ToList();

            Assert.Equal(2, constructors.Count);

            Assert.Equal("Student", constructors[0].Name);
            Assert.Equal("public", constructors[0].Accessability);

            Assert.Equal("Student", constructors[1].Name);
            Assert.Equal("private", constructors[1].Accessability);
        }

        [Fact]
        public void Analyze_ShouldDetectConstructorParameters()
        {
            string sourceCode = """
        public class Student
        {
            public Student(string name, int age)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var constructor = result.Classes.First()
                .Constructors.First();

            Assert.Equal(2, constructor.Parameters.Count());

            Assert.Equal("name", constructor.Parameters.ElementAt(0).Name);
            Assert.Equal("string", constructor.Parameters.ElementAt(0).Type);

            Assert.Equal("age", constructor.Parameters.ElementAt(1).Name);
            Assert.Equal("int", constructor.Parameters.ElementAt(1).Type);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyParameters_WhenConstructorHasNoParameters()
        {
            string sourceCode = """
        public class Student
        {
            public Student()
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var constructor = result.Classes.First()
                .Constructors.First();

            Assert.Empty(constructor.Parameters);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyConstructors_WhenClassHasNoExplicitConstructor()
        {
            string sourceCode = """
        public class Student
        {
            public int Id { get; set; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            Assert.Empty(result.Classes.First().Constructors);
        }

        [Fact]
        public void Analyze_ShouldDetectEnum()
        {
            // Arrange
            var sourceCode = """
        public enum UserRole
        {
            Admin,
            Teacher,
            Student
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.Enums);

            var enumInfo = result.Enums.First();

            Assert.Equal("UserRole", enumInfo.Name);
            Assert.Equal(3, enumInfo.Members.Count());

            Assert.Equal("Admin", enumInfo.Members.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectEnumMemberValues()
        {
            // Arrange
            var sourceCode = """
        public enum UserRole
        {
            Admin = 10,
            Teacher = 20,
            Student = 30
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var members = result.Enums.First().Members.ToList();

            Assert.Equal("10", members[0].Value);
            Assert.Equal("20", members[1].Value);
            Assert.Equal("30", members[2].Value);
        }

        [Fact]
        public void Analyze_ShouldDetectImplicitEnumMemberValues()
        {
            // Arrange
            var sourceCode = """
        public enum UserRole
        {
            Admin,
            Teacher,
            Student
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var members = result.Enums.First().Members.ToList();

            Assert.Equal("0", members[0].Value);
            Assert.Equal("1", members[1].Value);
            Assert.Equal("2", members[2].Value);
        }

        [Fact]
        public void Analyze_ShouldDetectEnumNamespaceAndFullName()
        {
            // Arrange
            var sourceCode = """
        namespace MyApp.Models;

        public enum UserRole
        {
            Admin,
            Student
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var enumInfo = result.Enums.First();

            Assert.Equal("UserRole", enumInfo.Name);
            Assert.Equal("MyApp.Models", enumInfo.Namespace);
            Assert.Equal("MyApp.Models.UserRole", enumInfo.FullName);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyEnums_WhenNoEnumsExist()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            public string Name { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.Enums);
        }

        [Fact]
        public void Analyze_ShouldDetectStruct()
        {
            // Arrange
            var sourceCode = """
        public struct Point
        {
            public int X { get; set; }
            public int Y { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.Structs);

            var structInfo = result.Structs.First();

            Assert.Equal("Point", structInfo.Name);
            Assert.Equal(2, structInfo.Properties.Count());
        }

        [Fact]
        public void Analyze_ShouldDetectStructMethods()
        {
            // Arrange
            var sourceCode = """
        public struct Point
        {
            public double CalculateDistance()
            {
                return 0;
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var structInfo = result.Structs.First();

            Assert.Single(structInfo.Methods);

            Assert.Equal("CalculateDistance", structInfo.Methods.First().Name);
            Assert.Equal("double", structInfo.Methods.First().ReturnType);
        }

        [Fact]
        public void Analyze_ShouldDetectStructFields()
        {
            // Arrange
            var sourceCode = """
        public struct Point
        {
            public int X;
            private int Y;
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var fields = result.Structs.First().Fields.ToList();

            Assert.Equal(2, fields.Count);
            Assert.Equal("X", fields[0].Name);
            Assert.Equal("Y", fields[1].Name);
        }

        [Fact]
        public void Analyze_ShouldDetectStructConstructors()
        {
            // Arrange
            var sourceCode = """
        public struct Point
        {
            public int X;
            public int Y;

            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var constructor = result.Structs.First().Constructors.First();

            Assert.Equal("Point", constructor.Name);
            Assert.Equal(2, constructor.Parameters.Count());
            Assert.Equal("x", constructor.Parameters.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectStructNamespaceAndFullName()
        {
            // Arrange
            var sourceCode = """
        namespace MyApp.Models;

        public struct Point
        {
            public int X;
            public int Y;
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var structInfo = result.Structs.First();

            Assert.Equal("Point", structInfo.Name);
            Assert.Equal("MyApp.Models", structInfo.Namespace);
            Assert.Equal("MyApp.Models.Point", structInfo.FullName);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyStructs_WhenNoStructsExist()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            public string Name { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.Structs);
        }

        [Fact]
        public void Analyze_ShouldDetectRecord()
        {
            // Arrange
            var sourceCode = """
        public record Student
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.Records);

            var record = result.Records.First();

            Assert.Equal("Student", record.Name);
            Assert.False(record.IsStruct);
            Assert.Equal(2, record.Properties.Count());
        }

        [Fact]
        public void Analyze_ShouldDetectRecordStruct()
        {
            // Arrange
            var sourceCode = """
        public record struct Point
        {
            public int X { get; set; }
            public int Y { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var record = result.Records.First();

            Assert.Equal("Point", record.Name);
            Assert.True(record.IsStruct);
            Assert.Equal(2, record.Properties.Count());
        }

        [Fact]
        public void Analyze_ShouldDetectRecordMethods()
        {
            // Arrange
            var sourceCode = """
        public record Student
        {
            public string GetDescription()
            {
                return "Student";
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var record = result.Records.First();

            Assert.Single(record.Methods);
            Assert.Equal("GetDescription", record.Methods.First().Name);
            Assert.Equal("string", record.Methods.First().ReturnType);
        }

        [Fact]
        public void Analyze_ShouldDetectRecordNamespaceAndFullName()
        {
            // Arrange
            var sourceCode = """
        namespace MyApp.Models;

        public record Student
        {
            public string Name { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var record = result.Records.First();

            Assert.Equal("Student", record.Name);
            Assert.Equal("MyApp.Models", record.Namespace);
            Assert.Equal("MyApp.Models.Student", record.FullName);
        }

        [Fact]
        public void Analyze_ShouldDetectPositionalRecordParameters()
        {
            // Arrange
            var sourceCode = """
        public record Student(string Name, int Age);
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var record = result.Records.First();

            Assert.Equal(2, record.Properties.Count());

            Assert.Contains(record.Properties,
                p => p.Name == "Name" && p.Type == "string");

            Assert.Contains(record.Properties,
                p => p.Name == "Age" && p.Type == "int");
        }

        [Fact]
        public void Analyze_ShouldNotDuplicatePositionalRecordProperties()
        {
            // Arrange
            var sourceCode = """
        public record Student(string Name, int Age)
        {
            public string Name { get; init; } = Name;
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var properties = result.Records.First().Properties.ToList();

            Assert.Equal(2, properties.Count);
            Assert.Single(properties, p => p.Name == "Name");
            Assert.Single(properties, p => p.Name == "Age");
        }

        [Fact]
        public void Analyze_ShouldDetectPositionalAndAdditionalRecordProperties()
        {
            // Arrange
            var sourceCode = """
        public record Student(string Name, int Age)
        {
            public string Email { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var properties = result.Records.First().Properties.ToList();

            Assert.Equal(3, properties.Count);

            Assert.Contains(properties, p => p.Name == "Name" && p.Type == "string");
            Assert.Contains(properties, p => p.Name == "Age" && p.Type == "int");
            Assert.Contains(properties, p => p.Name == "Email" && p.Type == "string");
        }

        [Fact]
        public void Analyze_ShouldDetectClassAttributes()
        {
            // Arrange
            var sourceCode = """
        [System.Obsolete]
        public class Student
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var classInfo = result.Classes.First();

            Assert.Single(classInfo.Attributes);

            Assert.Equal(
                "System.ObsoleteAttribute",
                classInfo.Attributes.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectMethodAttributes()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            [System.Obsolete]
            public void Register()
            {
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = result.Classes.First().Methods.First();

            Assert.Single(method.Attributes);

            Assert.Equal(
                "System.ObsoleteAttribute",
                method.Attributes.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectPropertyAttributes()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            [System.Obsolete]
            public string Name { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var property = result.Classes.First().Properties.First();

            Assert.Single(property.Attributes);

            Assert.Equal(
                "System.ObsoleteAttribute",
                property.Attributes.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectAttributeArguments()
        {
            // Arrange
            var sourceCode = """
        [System.Obsolete("Use another class", true)]
        public class Student
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var attribute = result.Classes.First().Attributes.First();

            var arguments = attribute.Arguments.ToList();

            Assert.Equal(2, arguments.Count);
            Assert.Equal("\"Use another class\"", arguments[0]);
            Assert.Equal("true", arguments[1]);
        }

        [Fact]
        public void Analyze_ShouldDetectEnumMemberAttributes()
        {
            // Arrange
            var sourceCode = """
        public enum UserRole
        {
            [System.Obsolete]
            Admin,

            Student
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var members = result.Enums.First().Members.ToList();

            Assert.Single(members[0].Attributes);

            Assert.Equal(
                "System.ObsoleteAttribute",
                members[0].Attributes.First().Name);

            Assert.Empty(members[1].Attributes);
        }

        [Fact]
        public void Analyze_ShouldDetectClassGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public class Repository<T>
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var genericParameter = result.Classes.First()
                .GenericParameters.First();

            Assert.Equal("T", genericParameter.Name);
            Assert.Empty(genericParameter.Constraints);
        }

        [Fact]
        public void Analyze_ShouldDetectMultipleGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public class Dictionary<TKey, TValue>
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var parameters = result.Classes.First()
                .GenericParameters.ToList();

            Assert.Equal(2, parameters.Count);
            Assert.Equal("TKey", parameters[0].Name);
            Assert.Equal("TValue", parameters[1].Name);
        }

        [Fact]
        public void Analyze_ShouldDetectMethodGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public class Repository
        {
            public T GetById<T>(int id)
            {
                return default!;
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = result.Classes.First().Methods.First();

            Assert.Single(method.GenericParameters);
            Assert.Equal("T", method.GenericParameters.First().Name);
        }

        [Fact]
        public void Analyze_ShouldDetectGenericTypeConstraints()
        {
            // Arrange
            var sourceCode = """
    using System;

    public class Repository<T>
        where T : IDisposable
    {
    }
    """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var parameter = result.Classes.First()
                .GenericParameters.First();

            Assert.Contains("System.IDisposable", parameter.Constraints);
        }

        [Fact]
        public void Analyze_ShouldDetectMultipleGenericConstraints()
        {
            // Arrange
            var sourceCode = """
    using System;

    public class Repository<T>
        where T : class, IDisposable, new()
    {
    }
    """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var constraints = result.Classes.First()
                .GenericParameters.First()
                .Constraints.ToList();

            Assert.Contains("class", constraints);
            Assert.Contains("System.IDisposable", constraints);
            Assert.Contains("new()", constraints);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public interface IRepository<T>
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var parameter = result.Interfaces.First()
                .GenericParameters.First();

            Assert.Equal("T", parameter.Name);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyGenericParameters_WhenClassIsNotGeneric()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.Classes.First().GenericParameters);
        }

        [Fact]
        public void Analyze_ShouldDetectStructGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public struct Container<T>
        {
            public T Value { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var parameter = result.Structs.First()
                .GenericParameters.First();

            Assert.Equal("T", parameter.Name);
        }

        [Fact]
        public void Analyze_ShouldDetectRecordGenericParameters()
        {
            // Arrange
            var sourceCode = """
        public record Response<T>(T Data);
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var parameter = result.Records.First()
                .GenericParameters.First();

            Assert.Equal("T", parameter.Name);
        }

        [Fact]
        public void Analyze_ShouldDetectClassIndexer()
        {
            // Arrange
            var sourceCode = """
        public class StudentCollection
        {
            public string this[int index]
            {
                get => "Student";
                set { }
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var indexer = result.Classes.First().Indexers.First();

            Assert.Equal("this", indexer.Name);
            Assert.Equal("string", indexer.Type);
            Assert.Equal("public", indexer.Accessibility);
            Assert.True(indexer.HasGetter);
            Assert.True(indexer.HasSetter);
            Assert.Single(indexer.Parameters);
            Assert.Equal("index", indexer.Parameters.First().Name);
            Assert.Equal("int", indexer.Parameters.First().Type);
        }

        [Fact]
        public void Analyze_ShouldDetectIndexerWithGetterOnly()
        {
            // Arrange
            var sourceCode = """
        public class StudentCollection
        {
            public string this[int index]
            {
                get => "Student";
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var indexer = result.Classes.First().Indexers.First();

            Assert.True(indexer.HasGetter);
            Assert.False(indexer.HasSetter);
        }

        [Fact]
        public void Analyze_ShouldDetectIndexerWithInit()
        {
            // Arrange
            var sourceCode = """
        public class StudentCollection
        {
            public string this[int index]
            {
                get => "Student";
                init { }
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var indexer = result.Classes.First().Indexers.First();

            Assert.True(indexer.HasGetter);
            Assert.True(indexer.HasSetter);
        }

        [Fact]
        public void Analyze_ShouldDetectInterfaceIndexer()
        {
            // Arrange
            var sourceCode = """
        public interface IStudentCollection
        {
            string this[int index] { get; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var indexer = result.Interfaces.First().Indexers.First();

            Assert.Equal("string", indexer.Type);
            Assert.True(indexer.HasGetter);
            Assert.False(indexer.HasSetter);
        }

        [Fact]
        public void Analyze_ShouldDetectStructIndexer()
        {
            // Arrange
            var sourceCode = """
        public struct NumberCollection
        {
            public int this[int index]
            {
                get => index;
            }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var indexer = result.Structs.First().Indexers.First();

            Assert.Equal("int", indexer.Type);
            Assert.True(indexer.HasGetter);
        }

        [Fact]
        public void Analyze_ShouldReturnEmptyIndexers_WhenClassHasNoIndexers()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            public string Name { get; set; }
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.Classes.First().Indexers);
        }

        [Fact]
        public void Analyze_ShouldDetectFieldDependency()
        {
            // Arrange
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            private StudentRepository repository;
        }
        """;

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var dependency = Assert.Single(result.Dependancies);

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("Field", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectPropertyDependency()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public StudentRepository Repository { get; set; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(result.Dependancies);

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("Property", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectConstructorDependency()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            private readonly StudentRepository repository;

            public StudentService(StudentRepository repository)
            {
                this.repository = repository;
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            DependancyInfo dependency = Assert.Single(result.Dependancies, d => d.DependancyType == "Constructor");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("Constructor", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectMethodParameterDependency()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public void Save(StudentRepository repository)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            DependancyInfo dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "MethodParameter");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("MethodParameter", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectMethodReturnTypeDependency()
        {
            var sourceCode = """
        public class Student
        {
        }

        public class StudentService
        {
            public Student GetStudent()
            {
                return new Student();
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            DependancyInfo dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "MethodReturnType");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("Student", dependency.TargetType);
            Assert.Equal("MethodReturnType", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectLocalVariableDependency()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public void Process()
            {
                StudentRepository repository =
                    new StudentRepository();
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            DependancyInfo dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "LocalVariable");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("LocalVariable", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectObjectCreationDependency()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public void Process()
            {
                var repository = new StudentRepository();
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            DependancyInfo dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "ObjectCreation");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
            Assert.Equal("ObjectCreation", dependency.DependancyType);
        }

        [Fact]
        public void Analyze_ShouldDetectFieldDependencyFromArray()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            private StudentRepository[] repositories;
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Field");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectFieldDependencyFromGenericType()
        {
            var sourceCode = """
        using System.Collections.Generic;

        public class StudentRepository
        {
        }

        public class StudentService
        {
            private List<StudentRepository> repositories;
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Field");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectPropertyDependencyFromArray()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public StudentRepository[] Repositories { get; set; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Property");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectPropertyDependencyFromGenericType()
        {
            var sourceCode = """
        using System.Collections.Generic;

        public class StudentRepository
        {
        }

        public class StudentService
        {
            public List<StudentRepository> Repositories { get; set; }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Property");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectConstructorDependencyFromArray()
        {
            var sourceCode = """
        public class StudentRepository
        {
        }

        public class StudentService
        {
            public StudentService(StudentRepository[] repositories)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Constructor");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectConstructorDependencyFromGenericType()
        {
            var sourceCode = """
        using System.Collections.Generic;

        public class StudentRepository
        {
        }

        public class StudentService
        {
            public StudentService(List<StudentRepository> repositories)
            {
            }
        }
        """;

            var result = analyzer.Analyze(sourceCode);

            var dependency = Assert.Single(
                result.Dependancies,
                d => d.DependancyType == "Constructor");

            Assert.Equal("StudentService", dependency.SourceType);
            Assert.Equal("StudentRepository", dependency.TargetType);
        }

        [Fact]
        public void Analyze_ShouldDetectDelegates()
        {
            // Arrange
            var sourceCode = """
        public delegate void NotificationHandler(string message);
        public delegate int Calculate(int x, int y);
        internal delegate bool Validator(string input);
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(3, result.Delegates.Count());

            var notificationHandler = result.Delegates
                .First(d => d.Name == "NotificationHandler");

            Assert.Equal("void", notificationHandler.ReturnType);
            Assert.Equal("public", notificationHandler.Accessibility);
            Assert.Single(notificationHandler.Parameters);
            Assert.Equal("string", notificationHandler.Parameters.First().Type);

            var calculate = result.Delegates
                .First(d => d.Name == "Calculate");

            Assert.Equal("int", calculate.ReturnType);
            Assert.Equal(2, calculate.Parameters.Count());

            var validator = result.Delegates
                .First(d => d.Name == "Validator");

            Assert.Equal("bool", validator.ReturnType);
            Assert.Equal("internal", validator.Accessibility);
        }

        [Fact]
        public void Analyze_ShouldDetectGenericDelegates()
        {
            // Arrange
            var sourceCode = """
        public delegate T Transformer<T>(T input);
        public delegate TResult Converter<T, TResult>(T value);
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(2, result.Delegates.Count());

            var transformer = result.Delegates
                .First(d => d.Name == "Transformer");

            Assert.Equal("T", transformer.ReturnType);
            Assert.Contains("T", transformer.GenericParameters);
            Assert.Equal("T", transformer.Parameters.First().Type);

            var converter = result.Delegates
                .First(d => d.Name == "Converter");

            Assert.Equal("TResult", converter.ReturnType);
            Assert.Contains("T", converter.GenericParameters);
            Assert.Contains("TResult", converter.GenericParameters);
            Assert.Equal("T", converter.Parameters.First().Type);
        }

        [Fact]
        public void Analyze_ShouldDetectExtensionMethods()
        {
            // Arrange
            var sourceCode = """
        public static class StringExtensions
        {
            public static bool IsLong(this string value, int length)
            {
                return value.Length > length;
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.ExtensionMethods);

            var extensionMethod = result.ExtensionMethods.First();

            Assert.Equal("IsLong", extensionMethod.Name);
            Assert.Equal("StringExtensions", extensionMethod.DeclaringType);
            Assert.Equal("string", extensionMethod.ExtendedType);
            Assert.Equal("bool", extensionMethod.ReturnType);
            Assert.Equal("public", extensionMethod.Accessibility);

            Assert.Single(extensionMethod.Parameters);
            Assert.Equal("length", extensionMethod.Parameters.First().Name);
            Assert.Equal("int", extensionMethod.Parameters.First().Type);
        }

        [Fact]
        public void Analyze_ShouldDetectNestedTypes()
        {
            // Arrange
            var sourceCode = """
        public class University
        {
            public class Student
            {
            }

            private class Professor
            {
            }

            public interface IUniversityService
            {
            }

            public struct Address
            {
            }

            public enum UniversityType
            {
                Public,
                Private
            }

            public record UniversityInfo(string Name);
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(6, result.NestedTypes.Count());

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "Student" &&
                n.DeclaringType == "University" &&
                n.TypeKind == "Class" &&
                n.Accessibility == "public");

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "Professor" &&
                n.TypeKind == "Class" &&
                n.Accessibility == "private");

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "IUniversityService" &&
                n.TypeKind == "Interface");

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "Address" &&
                n.TypeKind == "Struct");

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "UniversityType" &&
                n.TypeKind == "Enum");

            Assert.Contains(result.NestedTypes, n =>
                n.Name == "UniversityInfo" &&
                n.TypeKind == "Record");
        }

        [Fact]
        public void Analyze_ShouldDetectAsyncMethods()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class StudentService
        {
            public async Task<string> GetStudentAsync()
            {
                await Task.Delay(100);
                var name = await Task.FromResult("Alexander");

                return name;
            }

            private async Task SaveStudentAsync()
            {
                await Task.Delay(100);
            }

            public string GetName()
            {
                return "Student";
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(2, result.AsyncMethods.Count());

            var getStudent = result.AsyncMethods
                .First(m => m.Name == "GetStudentAsync");

            Assert.Equal("StudentService", getStudent.DeclaringType);
            Assert.Equal("System.Threading.Tasks.Task<string>", getStudent.ReturnType);
            Assert.Equal("public", getStudent.Accessibility);
            Assert.Equal(2, getStudent.AwaitCount);
            Assert.Equal(2, getStudent.AwaitedExpressions.Count());

            var saveStudent = result.AsyncMethods
                .First(m => m.Name == "SaveStudentAsync");

            Assert.Equal("private", saveStudent.Accessibility);
            Assert.Equal(1, saveStudent.AwaitCount);
        }

        [Fact]
        public void Analyze_ShouldDetectAsyncMethodsWithValueTask()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class DataService
        {
            public async ValueTask<int> GetDataAsync()
            {
                await Task.Delay(100);
                return await Task.FromResult(42);
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal("GetDataAsync", method.Name);
            Assert.Equal(
                "System.Threading.Tasks.ValueTask<int>",
                method.ReturnType);
            Assert.Equal(2, method.AwaitCount);
            Assert.Equal(2, method.AwaitedExpressions.Count());
        }

        [Fact]
        public void Analyze_ShouldNotCountAwaitExpressionsFromNestedFunctions()
        {
            // Arrange
            var sourceCode = """
        using System;
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task ProcessAsync()
            {
                await Task.Delay(1);

                Func<Task> operation = async () =>
                {
                    await Task.Delay(2);
                };

                async Task InnerAsync()
                {
                    await Task.Delay(3);
                }
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal("ProcessAsync", method.Name);
            Assert.Equal(1, method.AwaitCount);
            Assert.Single(method.AwaitedExpressions);
            Assert.Equal("Task.Delay(1)", method.AwaitedExpressions.First());
        }

        [Fact]
        public void Analyze_ShouldDetectAsyncLambdaExpressions()
        {
            // Arrange
            var sourceCode = """
        using System;
        using System.Threading.Tasks;

        public class DataService
        {
            public void Process()
            {
                Func<Task> operation = async () =>
                {
                    await Task.Delay(100);
                };
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Empty(result.AsyncMethods);
        }

        [Fact]
        public void Analyze_ShouldDetectAsyncMethodsWithoutAwait()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task<int> GetValueAsync()
            {
                return 42;
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal("GetValueAsync", method.Name);
            Assert.Equal(0, method.AwaitCount);
            Assert.Empty(method.AwaitedExpressions);
        }

        [Fact]
        public void Analyze_ShouldDetectGenericAsyncMethods()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task<T> GetDataAsync<T>(T value)
            {
                await Task.Delay(100);
                return value;
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal("GetDataAsync", method.Name);
            Assert.Equal("System.Threading.Tasks.Task<T>", method.ReturnType);
            Assert.Equal(1, method.AwaitCount);
        }

        [Fact]
        public void Analyze_ShouldDetectAwaitExpressionsInsideControlFlow()
        {
            // Arrange
            var sourceCode = """
        using System.Collections.Generic;
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task ProcessAsync(IEnumerable<int> values)
            {
                if (values != null)
                {
                    await Task.Delay(1);
                }
                else
                {
                    await Task.Delay(2);
                }

                foreach (var value in values)
                {
                    await Task.Delay(value);
                }
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal(3, method.AwaitCount);
            Assert.Equal(3, method.AwaitedExpressions.Count());
        }

        [Fact]
        public void Analyze_ShouldDetectAsyncMethodsInNestedTypes()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class OuterService
        {
            public class InnerService
            {
                public async Task LoadAsync()
                {
                    await Task.Delay(100);
                }
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            var method = Assert.Single(result.AsyncMethods);

            Assert.Equal("LoadAsync", method.Name);
            Assert.Equal("OuterService.InnerService", method.DeclaringType);
            Assert.Equal(1, method.AwaitCount);
        }

        [Fact]
        public void Analyze_ShouldDetectMultipleAsyncMethods()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task LoadAsync()
            {
                await Task.Delay(1);
            }

            private async Task SaveAsync()
            {
                await Task.Delay(2);
                await Task.Delay(3);
            }

            public async Task DeleteAsync()
            {
                await Task.Delay(4);
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(3, result.AsyncMethods.Count());

            Assert.Equal(1, result.AsyncMethods
                .First(m => m.Name == "LoadAsync").AwaitCount);

            Assert.Equal(2, result.AsyncMethods
                .First(m => m.Name == "SaveAsync").AwaitCount);

            Assert.Equal(1, result.AsyncMethods
                .First(m => m.Name == "DeleteAsync").AwaitCount);
        }

        [Fact]
        public void Analyze_ShouldCalculateTotalMethodsCorrectly()
        {
            // Arrange
            var sourceCode = """
        public class Student
        {
            public void Study() { }
            public void Sleep() { }
        }

        public interface IStudent
        {
            void Learn();
        }

        public struct Address
        {
            public void Validate() { }
        }

        public record Course(string Name)
        {
            public void Start() { }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(5, result.TotalMethods);
        }

        [Fact]
        public void Analyze_ShouldCalculateTotalCountsCorrectly()
        {
            // Arrange
            var sourceCode = """
        public class Student { }

        public interface IStudent { }

        public struct Address { }

        public record Course(string Name);

        public enum Status { Active, Inactive }

        public delegate void NotificationHandler(string message);
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(1, result.TotalClasses);
            Assert.Equal(1, result.TotalInterfaces);
            Assert.Equal(1, result.TotalStructs);
            Assert.Equal(1, result.TotalRecords);
            Assert.Equal(1, result.TotalEnums);
            Assert.Equal(1, result.TotalDelegates);
        }

        [Fact]
        public void Analyze_ShouldIncludeNestedClassesInBothCollections()
        {
            // Arrange
            var sourceCode = """
        public class University
        {
            public class Student
            {
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Equal(2, result.Classes.Count());
            Assert.Single(result.NestedTypes);

            Assert.Contains(result.Classes, c => c.Name == "Student");
            Assert.Contains(result.NestedTypes, n => n.Name == "Student");
        }

        [Fact]
        public void Analyze_ShouldIncludeExtensionMethodsInBothCollections()
        {
            // Arrange
            var sourceCode = """
        public static class StringExtensions
        {
            public static bool IsLong(this string value)
            {
                return value.Length > 10;
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.ExtensionMethods);

            var extensionClass = result.Classes
                .First(c => c.Name == "StringExtensions");

            Assert.Contains(extensionClass.Methods, m => m.Name == "IsLong");
        }

        [Fact]
        public void Analyze_ShouldIncludeAsyncMethodsInBothCollections()
        {
            // Arrange
            var sourceCode = """
        using System.Threading.Tasks;

        public class DataService
        {
            public async Task LoadAsync()
            {
                await Task.Delay(100);
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.AsyncMethods);

            var service = result.Classes
                .First(c => c.Name == "DataService");

            Assert.Contains(service.Methods, m => m.Name == "LoadAsync");
        }

        [Fact]
        public void Analyze_ShouldDetectDelegatesWithoutAddingThemToClasses()
        {
            // Arrange
            var sourceCode = """
        public delegate void NotificationHandler(string message);

        public class NotificationService
        {
            public void Notify() { }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.Single(result.Delegates);
            Assert.Single(result.Classes);

            Assert.Equal("NotificationHandler", result.Delegates.First().Name);
            Assert.Equal("NotificationService", result.Classes.First().Name);
        }

        [Fact]
        public void Analyze_ShouldHandleMultipleIndependentAnalyses()
        {
            // Arrange
            var analyzer = new CodeAnalyzer();

            var firstSource = """
        public class Student
        {
            public void Study() { }
        }
        """;

            var secondSource = """
        public class Teacher
        {
            public void Teach() { }
        }

        public delegate void NotificationHandler();
        """;

            // Act
            var firstResult = analyzer.Analyze(firstSource);
            var secondResult = analyzer.Analyze(secondSource);

            // Assert
            Assert.Single(firstResult.Classes);
            Assert.Equal("Student", firstResult.Classes.First().Name);
            Assert.Empty(firstResult.Delegates);

            Assert.Single(secondResult.Classes);
            Assert.Equal("Teacher", secondResult.Classes.First().Name);
            Assert.Single(secondResult.Delegates);

            Assert.Empty(secondResult.ExtensionMethods);
            Assert.Empty(secondResult.AsyncMethods);
        }

        [Fact]
        public void Analyze_ShouldDetectAllSupportedCodeElements()
        {
            // Arrange
            var sourceCode = """
        using System;
        using System.Threading.Tasks;

        public interface IRepository
        {
            void Save();
        }

        public class StudentService
        {
            private IRepository repository;

            public async Task SaveAsync()
            {
                await Task.Delay(1);
            }

            public class Student
            {
                public void Study() { }
            }
        }

        public struct Address
        {
            public void Validate() { }
        }

        public record Course(string Name);

        public enum Status
        {
            Active,
            Inactive
        }

        public delegate void NotificationHandler(string message);

        public static class StringExtensions
        {
            public static bool IsLong(this string value)
            {
                return value.Length > 10;
            }
        }
        """;

            var analyzer = new CodeAnalyzer();

            // Act
            var result = analyzer.Analyze(sourceCode);

            // Assert
            Assert.NotEmpty(result.Classes);
            Assert.NotEmpty(result.Interfaces);
            Assert.NotEmpty(result.Structs);
            Assert.NotEmpty(result.Records);
            Assert.NotEmpty(result.Enums);
            Assert.NotEmpty(result.Delegates);
            Assert.NotEmpty(result.ExtensionMethods);
            Assert.NotEmpty(result.NestedTypes);
            Assert.NotEmpty(result.AsyncMethods);
            Assert.NotEmpty(result.Dependancies);
        }
    }
}
