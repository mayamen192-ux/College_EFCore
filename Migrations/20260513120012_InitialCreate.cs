using Microsoft.EntityFrameworkCore.Migrations;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

#nullable disable

namespace College_EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    department_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    department_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    f_ids = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.department_id);
                });

            migrationBuilder.CreateTable(
                name: "Hostels",
                columns: table => new
                {
                    hostel_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hostel_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    no_of_seat = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hostels", x => x.hostel_id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    course_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    course_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    durantion = table.Column<int>(type: "int", nullable: false),
                    dept_ids = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.course_id);
                    table.ForeignKey(
                        name: "FK_Courses_Departments_dept_ids",
                        column: x => x.dept_ids,
                        principalTable: "Departments",
                        principalColumn: "department_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Exams",
                columns: table => new
                {
                    exam_code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    time = table.Column<int>(type: "int", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    room = table.Column<int>(type: "int", nullable: false),
                    dept_id = table.Column<int>(type: "int", nullable: false),
                    departmentsdepartment_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exams", x => x.exam_code);
                    table.ForeignKey(
                        name: "FK_Exams_Departments_departmentsdepartment_id",
                        column: x => x.departmentsdepartment_id,
                        principalTable: "Departments",
                        principalColumn: "department_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facutlies",
                columns: table => new
                {
                    F_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    salary = table.Column<double>(type: "float", nullable: false),
                    dep_id = table.Column<int>(type: "int", nullable: false),
                    Departmentsdepartment_id = table.Column<int>(type: "int", nullable: false),
                    FacultiesF_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facutlies", x => x.F_id);
                    table.ForeignKey(
                        name: "FK_Facutlies_Departments_Departmentsdepartment_id",
                        column: x => x.Departmentsdepartment_id,
                        principalTable: "Departments",
                        principalColumn: "department_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Facutlies_Facutlies_FacultiesF_id",
                        column: x => x.FacultiesF_id,
                        principalTable: "Facutlies",
                        principalColumn: "F_id",
                        onDelete: ReferentialAction.NoAction ,
                        onUpdate: ReferentialAction.NoAction
                        );
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    s_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    F_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    L_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    city = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    state = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    pin_code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_no = table.Column<int>(type: "int", nullable: false),
                    BOD = table.Column<DateOnly>(type: "date", nullable: false),
                    age = table.Column<int>(type: "int", nullable: false),
                    f_id = table.Column<int>(type: "int", nullable: false),
                    FacultiesF_id = table.Column<int>(type: "int", nullable: false),
                    hostel_ids = table.Column<int>(type: "int", nullable: false),
                    Student = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.s_id);
                    table.ForeignKey(
                        name: "FK_Students_Facutlies_FacultiesF_id",
                        column: x => x.FacultiesF_id,
                        principalTable: "Facutlies",
                        principalColumn: "F_id",
                        onDelete: ReferentialAction.NoAction, onUpdate: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Students_Hostels_Student",
                        column: x => x.Student,
                        principalTable: "Hostels",
                        principalColumn: "hostel_id",
                        onDelete: ReferentialAction.NoAction, onUpdate: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    subject_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    subject_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    f_idd = table.Column<int>(type: "int", nullable: false),
                    facultyF_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.subject_id);
                    table.ForeignKey(
                        name: "FK_Subjects_Facutlies_facultyF_id",
                        column: x => x.facultyF_id,
                        principalTable: "Facutlies",
                        principalColumn: "F_id",
                        onDelete: ReferentialAction.NoAction, onUpdate: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CourseStudent",
                columns: table => new
                {
                    Coursescourse_id = table.Column<int>(type: "int", nullable: false),
                    Studentss_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseStudent", x => new { x.Coursescourse_id, x.Studentss_id });
                    table.ForeignKey(
                        name: "FK_CourseStudent_Courses_Coursescourse_id",
                        column: x => x.Coursescourse_id,
                        principalTable: "Courses",
                        principalColumn: "course_id",
                        onDelete: ReferentialAction.NoAction,
                        onUpdate: ReferentialAction.NoAction
                        );
                    table.ForeignKey(
                        name: "FK_CourseStudent_Students_Studentss_id",
                        column: x => x.Studentss_id,
                        principalTable: "Students",
                        principalColumn: "s_id",
                        onDelete: ReferentialAction.Cascade,
                        onUpdate: ReferentialAction.NoAction

                        );
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_dept_ids",
                table: "Courses",
                column: "dept_ids");

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudent_Studentss_id",
                table: "CourseStudent",
                column: "Studentss_id");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_departmentsdepartment_id",
                table: "Exams",
                column: "departmentsdepartment_id");

            migrationBuilder.CreateIndex(
                name: "IX_Facutlies_Departmentsdepartment_id",
                table: "Facutlies",
                column: "Departmentsdepartment_id");

            migrationBuilder.CreateIndex(
                name: "IX_Facutlies_FacultiesF_id",
                table: "Facutlies",
                column: "FacultiesF_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_FacultiesF_id",
                table: "Students",
                column: "FacultiesF_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Student",
                table: "Students",
                column: "Student");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_facultyF_id",
                table: "Subjects",
                column: "facultyF_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseStudent");

            migrationBuilder.DropTable(
                name: "Exams");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Facutlies");

            migrationBuilder.DropTable(
                name: "Hostels");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
