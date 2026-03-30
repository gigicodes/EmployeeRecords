using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EmployeeLinqApp
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  MODELS
    // ═══════════════════════════════════════════════════════════════════════════

    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public string Role { get; set; } = "";
        public decimal Salary { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
        public string[] Skills { get; set; } = Array.Empty<string>();

        public override string ToString() =>
            $"[{Id:D3}] {Name,-22} | {Department,-14} | {Role,-22} | ${Salary,9:N0} | {YearsOfExperience,2} yrs | {(IsActive ? "Active" : "Inactive")}";
    }

    class Department
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public int Budget { get; set; }
        public string Manager { get; set; } = "";
    }

    class PerformanceRecord
    {
        public int EmployeeId { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }   // 1.0 – 5.0
        public string Notes { get; set; } = "";
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  DATA STORE
    // ═══════════════════════════════════════════════════════════════════════════

    static class DataStore
    {
        private static int _nextId = 16;
        public static int NextId() => _nextId++;

        public static List<Employee> Employees { get; } = new()
        {
            new() { Id=1,  Name="Alice Johnson",  Department="Engineering", Role="Senior Engineer",    Salary=120000, YearsOfExperience=8,  HireDate=new(2016,3,15),  IsActive=true,  Skills=new[]{"C#","Azure","SQL"}            },
            new() { Id=2,  Name="Bob Smith",       Department="Engineering", Role="Junior Engineer",    Salary=75000,  YearsOfExperience=2,  HireDate=new(2022,7,1),   IsActive=true,  Skills=new[]{"Python","Docker"}              },
            new() { Id=3,  Name="Carol White",     Department="Marketing",   Role="Marketing Manager",  Salary=95000,  YearsOfExperience=6,  HireDate=new(2018,1,20),  IsActive=true,  Skills=new[]{"SEO","Analytics","Ads"}       },
            new() { Id=4,  Name="David Brown",     Department="HR",          Role="HR Specialist",      Salary=65000,  YearsOfExperience=4,  HireDate=new(2020,5,10),  IsActive=true,  Skills=new[]{"Recruiting","HRIS"}           },
            new() { Id=5,  Name="Eva Martinez",    Department="Engineering", Role="Tech Lead",          Salary=145000, YearsOfExperience=12, HireDate=new(2012,9,3),   IsActive=true,  Skills=new[]{"C#","Kubernetes","Azure","Go"} },
            new() { Id=6,  Name="Frank Lee",       Department="Finance",     Role="Financial Analyst",  Salary=85000,  YearsOfExperience=5,  HireDate=new(2019,11,28), IsActive=true,  Skills=new[]{"Excel","SAP","SQL"}            },
            new() { Id=7,  Name="Grace Kim",       Department="Marketing",   Role="Content Strategist", Salary=70000,  YearsOfExperience=3,  HireDate=new(2021,2,14),  IsActive=true,  Skills=new[]{"Copywriting","SEO"}           },
            new() { Id=8,  Name="Henry Wilson",    Department="Engineering", Role="DevOps Engineer",    Salary=110000, YearsOfExperience=7,  HireDate=new(2017,6,22),  IsActive=false, Skills=new[]{"Docker","Kubernetes","CI/CD"}  },
            new() { Id=9,  Name="Isla Turner",     Department="Finance",     Role="CFO",                Salary=200000, YearsOfExperience=20, HireDate=new(2004,4,1),   IsActive=true,  Skills=new[]{"Strategy","M&A","Excel"}      },
            new() { Id=10, Name="Jack Davis",      Department="HR",          Role="HR Director",        Salary=130000, YearsOfExperience=15, HireDate=new(2009,8,17),  IsActive=true,  Skills=new[]{"Leadership","Recruiting"}     },
            new() { Id=11, Name="Karen Thompson",  Department="Engineering", Role="QA Engineer",        Salary=80000,  YearsOfExperience=4,  HireDate=new(2020,3,5),   IsActive=true,  Skills=new[]{"Selenium","Python","SQL"}     },
            new() { Id=12, Name="Liam Harris",     Department="Marketing",   Role="SEO Specialist",     Salary=60000,  YearsOfExperience=2,  HireDate=new(2022,10,11), IsActive=false, Skills=new[]{"SEO","Google Ads"}            },
            new() { Id=13, Name="Mia Clark",       Department="Engineering", Role="Software Architect", Salary=160000, YearsOfExperience=14, HireDate=new(2010,7,30),  IsActive=true,  Skills=new[]{"C#","System Design","Azure"}  },
            new() { Id=14, Name="Noah Lewis",      Department="Finance",     Role="Accountant",         Salary=72000,  YearsOfExperience=3,  HireDate=new(2021,1,8),   IsActive=true,  Skills=new[]{"Excel","QuickBooks"}          },
            new() { Id=15, Name="Olivia Walker",   Department="HR",          Role="Recruiter",          Salary=58000,  YearsOfExperience=1,  HireDate=new(2023,6,19),  IsActive=true,  Skills=new[]{"LinkedIn","Recruiting"}       },
        };

        public static List<Department> Departments { get; } = new()
        {
            new() { Name="Engineering", Location="New York",    Budget=2_000_000, Manager="Eva Martinez" },
            new() { Name="Marketing",   Location="Los Angeles", Budget=800_000,   Manager="Carol White"  },
            new() { Name="HR",          Location="Chicago",     Budget=500_000,   Manager="Jack Davis"   },
            new() { Name="Finance",     Location="New York",    Budget=1_200_000, Manager="Isla Turner"  },
        };

        public static List<PerformanceRecord> PerformanceRecords { get; } = new()
        {
            new() { EmployeeId=1,  Year=2023, Rating=4.5, Notes="Excellent delivery on cloud migration."         },
            new() { EmployeeId=1,  Year=2024, Rating=4.8, Notes="Led team of 6, zero production incidents."      },
            new() { EmployeeId=2,  Year=2023, Rating=3.2, Notes="Good progress, needs better code review skills."},
            new() { EmployeeId=3,  Year=2023, Rating=4.0, Notes="Strong campaign, 30% lead increase."            },
            new() { EmployeeId=5,  Year=2023, Rating=4.9, Notes="Exceptional leadership and technical depth."    },
            new() { EmployeeId=5,  Year=2024, Rating=5.0, Notes="Delivered platform on time and under budget."   },
            new() { EmployeeId=6,  Year=2023, Rating=3.8, Notes="Solid analyst, on track for senior role."       },
            new() { EmployeeId=9,  Year=2023, Rating=4.7, Notes="Successfully closed Series B."                  },
            new() { EmployeeId=10, Year=2023, Rating=4.2, Notes="Reduced time-to-hire by 25%."                   },
            new() { EmployeeId=11, Year=2024, Rating=4.1, Notes="Built out full regression suite."               },
            new() { EmployeeId=13, Year=2023, Rating=4.6, Notes="Architected microservices platform."            },
            new() { EmployeeId=13, Year=2024, Rating=4.8, Notes="Mentored 3 junior engineers to mid-level."      },
        };
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  QUERY LIBRARY
    // ═══════════════════════════════════════════════════════════════════════════

    static class Queries
    {
        // ── Basic ──────────────────────────────────────────────────────────────

        public static IEnumerable<Employee> All() =>
            DataStore.Employees.OrderBy(e => e.Department).ThenBy(e => e.Name);

        public static Employee? FindById(int id) =>
            DataStore.Employees.FirstOrDefault(e => e.Id == id);

        public static IEnumerable<Employee> Search(string term) =>
            DataStore.Employees.Where(e =>
                e.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.Role.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.Department.Contains(term, StringComparison.OrdinalIgnoreCase));

        // ── Filtering / Sorting ────────────────────────────────────────────────

        public static IEnumerable<Employee> ByDepartment(string dept) =>
            DataStore.Employees
                .Where(e => e.Department.Equals(dept, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(e => e.Salary);

        public static IEnumerable<Employee> HighEarners(decimal threshold) =>
            DataStore.Employees
                .Where(e => e.IsActive && e.Salary > threshold)
                .OrderByDescending(e => e.Salary);

        public static IEnumerable<Employee> RecentHires(int years) =>
            DataStore.Employees
                .Where(e => e.HireDate >= DateTime.Now.AddYears(-years))
                .OrderBy(e => e.HireDate);

        // ── Aggregation ────────────────────────────────────────────────────────

        public static (int Count, decimal Total, decimal Avg, decimal Min, decimal Max)
            SalaryStats(string? dept = null)
        {
            var q = DataStore.Employees.Where(e => e.IsActive);
            if (dept != null) q = q.Where(e => e.Department == dept);
            var list = q.ToList();
            if (!list.Any()) return (0, 0, 0, 0, 0);
            return (list.Count,
                    list.Sum(e => e.Salary),
                    list.Average(e => e.Salary),
                    list.Min(e => e.Salary),
                    list.Max(e => e.Salary));
        }

        // ── Joins ──────────────────────────────────────────────────────────────

        // Inner join: employee + dept
        public static IEnumerable<(Employee Emp, Department Dept)> WithDept() =>
            DataStore.Employees.Join(DataStore.Departments,
                e => e.Department, d => d.Name, (e, d) => (e, d));

        // Multi-join with let clause: employee + dept + latest perf review
        public static IEnumerable<dynamic> FullProfile() =>
            (from e in DataStore.Employees
             join d in DataStore.Departments on e.Department equals d.Name
             let perf = DataStore.PerformanceRecords
                            .Where(p => p.EmployeeId == e.Id)
                            .OrderByDescending(p => p.Year)
                            .FirstOrDefault()
             select new
             {
                 e.Id,
                 e.Name,
                 e.Role,
                 e.Salary,
                 e.IsActive,
                 Location = d.Location,
                 Manager = d.Manager,
                 LatestRating = perf != null ? (double?)perf.Rating : null,
                 RatingYear = perf?.Year
             }).Cast<dynamic>();

        // Left join via GroupJoin: employees WITH or WITHOUT performance records
        public static IEnumerable<dynamic> LeftJoinPerf() =>
            (from e in DataStore.Employees
             join p in DataStore.PerformanceRecords on e.Id equals p.EmployeeId into perfGroup
             from perf in perfGroup.DefaultIfEmpty()
             orderby e.Name, perf?.Year
             select new { e.Name, e.Department, Year = perf?.Year, Rating = (double?)perf?.Rating })
            .Cast<dynamic>();

        // Budget vs payroll (GroupJoin — departments with all their employees)
        public static IEnumerable<dynamic> BudgetReport() =>
            DataStore.Departments
                .GroupJoin(DataStore.Employees.Where(e => e.IsActive),
                           d => d.Name, e => e.Department,
                           (d, emps) =>
                           {
                               var list = emps.ToList();
                               decimal payroll = list.Sum(e => e.Salary);
                               return (dynamic)new
                               {
                                   d.Name,
                                   d.Budget,
                                   d.Location,
                                   d.Manager,
                                   Headcount = list.Count,
                                   ActualPayroll = payroll,
                                   Remaining = d.Budget - payroll,
                                   IsOverBudget = payroll > d.Budget
                               };
                           });

        // ── Set Operations ─────────────────────────────────────────────────────

        public static IEnumerable<string> SharedSkills(string deptA, string deptB)
        {
            IEnumerable<string> Skills(string d) =>
                DataStore.Employees.Where(e => e.Department == d).SelectMany(e => e.Skills);
            return Skills(deptA).Intersect(Skills(deptB), StringComparer.OrdinalIgnoreCase).Distinct();
        }

        public static IEnumerable<string> AllSkills() =>
            DataStore.Employees.SelectMany(e => e.Skills)
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(s => s);

        public static IEnumerable<string> UniqueSkillsFor(string dept)
        {
            var deptSkills = DataStore.Employees.Where(e => e.Department == dept).SelectMany(e => e.Skills);
            var otherSkills = DataStore.Employees.Where(e => e.Department != dept).SelectMany(e => e.Skills);
            return deptSkills.Except(otherSkills, StringComparer.OrdinalIgnoreCase).Distinct();
        }

        // ── Advanced ───────────────────────────────────────────────────────────

        // Salary percentile rank (Select with index)
        public static IEnumerable<dynamic> SalaryPercentiles()
        {
            var sorted = DataStore.Employees.Where(e => e.IsActive)
                             .OrderBy(e => e.Salary).ToList();
            int total = sorted.Count;
            return sorted.Select((e, i) => (dynamic)new
            {
                e.Name,
                e.Department,
                e.Salary,
                Percentile = Math.Round((double)(i + 1) / total * 100, 1)
            });
        }

        // Correlated subquery: employees above their dept average
        public static IEnumerable<dynamic> AboveDeptAverage() =>
            (from e in DataStore.Employees
             where e.IsActive
             let deptAvg = DataStore.Employees
                               .Where(x => x.Department == e.Department && x.IsActive)
                               .Average(x => x.Salary)
             where e.Salary > deptAvg
             orderby e.Department, e.Salary descending
             select new { e.Name, e.Department, e.Salary, DeptAvg = deptAvg, Delta = e.Salary - deptAvg })
            .Cast<dynamic>();

        // Paginate (Skip / Take)
        public static (IEnumerable<Employee> Page, int TotalPages) Paginate(int page, int size)
        {
            var src = DataStore.Employees.OrderBy(e => e.Name).ToList();
            int total = (int)Math.Ceiling(src.Count / (double)size);
            return (src.Skip((page - 1) * size).Take(size), total);
        }

        // Salary leaderboard via Zip
        public static IEnumerable<string> SalaryLeaderboard() =>
            Enumerable.Range(1, DataStore.Employees.Count(e => e.IsActive))
                .Zip(DataStore.Employees.Where(e => e.IsActive).OrderByDescending(e => e.Salary),
                     (rank, emp) => $"#{rank,-3} {emp.Name,-24} {emp.Salary:C0}");

        // Flatten skills (SelectMany)
        public static IEnumerable<dynamic> SkillRoster() =>
            DataStore.Employees
                .SelectMany(e => e.Skills, (e, skill) => new { e.Name, e.Department, Skill = skill })
                .OrderBy(x => x.Skill).ThenBy(x => x.Name)
                .Cast<dynamic>();

        // Performance leaderboard
        public static IEnumerable<dynamic> PerfLeaderboard() =>
            DataStore.PerformanceRecords
                .GroupBy(p => p.EmployeeId)
                .Select(g => new
                {
                    Employee = DataStore.Employees.FirstOrDefault(e => e.Id == g.Key)?.Name ?? "?",
                    Department = DataStore.Employees.FirstOrDefault(e => e.Id == g.Key)?.Department ?? "",
                    AvgRating = g.Average(p => p.Rating),
                    Reviews = g.Count()
                })
                .OrderByDescending(x => x.AvgRating)
                .Cast<dynamic>();
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  CRUD MANAGER
    // ═══════════════════════════════════════════════════════════════════════════

    static class CrudManager
    {
        public static void Add()
        {
            UI.Sub("Add New Employee");
            string name = Ask("Full name");
            string dept = AskDept();
            string role = Ask("Role / Job title");
            decimal sal = decimal.Parse(Ask("Salary (numbers only)"));
            int exp = int.Parse(Ask("Years of experience"));
            string sk = Ask("Skills (comma-separated)");

            var emp = new Employee
            {
                Id = DataStore.NextId(),
                Name = name,
                Department = dept,
                Role = role,
                Salary = sal,
                YearsOfExperience = exp,
                HireDate = DateTime.Today,
                IsActive = true,
                Skills = sk.Split(',').Select(s => s.Trim()).ToArray()
            };
            DataStore.Employees.Add(emp);
            UI.Ok($"'{emp.Name}' added with ID [{emp.Id:D3}].");
        }

        public static void Update()
        {
            UI.Sub("Update Employee");
            var emp = FindEmp(); if (emp == null) return;
            UI.Info($"Editing: {emp.Name}  (leave blank to keep current)");

            string n = Ask($"Name [{emp.Name}]"); if (!string.IsNullOrWhiteSpace(n)) emp.Name = n;
            string d = Ask($"Department [{emp.Department}]"); if (!string.IsNullOrWhiteSpace(d)) emp.Department = d;
            string r = Ask($"Role [{emp.Role}]"); if (!string.IsNullOrWhiteSpace(r)) emp.Role = r;
            string s = Ask($"Salary [{emp.Salary:N0}]"); if (decimal.TryParse(s, out var sv)) emp.Salary = sv;
            string x = Ask($"Years exp [{emp.YearsOfExperience}]"); if (int.TryParse(x, out var xv)) emp.YearsOfExperience = xv;

            UI.Ok("Employee updated.");
        }

        public static void Toggle()
        {
            UI.Sub("Deactivate / Reactivate");
            var emp = FindEmp(); if (emp == null) return;
            emp.IsActive = !emp.IsActive;
            UI.Ok($"{emp.Name} → {(emp.IsActive ? "ACTIVE" : "INACTIVE")}.");
        }

        public static void Delete()
        {
            UI.Sub("Delete Employee");
            var emp = FindEmp(); if (emp == null) return;
            Console.Write($"  Delete '{emp.Name}'? (y/n) ");
            if (Console.ReadLine()?.Trim().ToLower() == "y")
            { DataStore.Employees.Remove(emp); UI.Ok("Deleted."); }
            else UI.Info("Cancelled.");
        }

        public static void AddReview()
        {
            UI.Sub("Add Performance Review");
            var emp = FindEmpByName(); if (emp == null) return;
            int yr = int.Parse(Ask($"Year [{DateTime.Now.Year}]").Or($"{DateTime.Now.Year}"));
            double rt = double.Parse(Ask("Rating (1.0–5.0)"));
            string note = Ask("Notes");
            DataStore.PerformanceRecords.Add(new() { EmployeeId = emp.Id, Year = yr, Rating = rt, Notes = note });
            UI.Ok($"Review added for {emp.Name} ({yr}): {rt:F1} ★");
        }

        static Employee? FindEmp()
        {
            Console.Write("  Employee ID: ");
            var emp = DataStore.Employees.FirstOrDefault(e => e.Id == int.Parse(Console.ReadLine() ?? "0"));
            if (emp == null) UI.Err("Not found.");
            return emp;
        }

        static Employee? FindEmpByName()
        {
            Console.Write("  Employee name (or partial): ");
            var matches = Queries.Search(Console.ReadLine() ?? "").ToList();
            if (!matches.Any()) { UI.Err("No match."); return null; }
            if (matches.Count == 1) return matches[0];
            for (int i = 0; i < matches.Count; i++)
                Console.WriteLine($"  [{i}] {matches[i].Name}");
            Console.Write("  Choose index: ");
            return matches[int.Parse(Console.ReadLine() ?? "0")];
        }

        static string Ask(string label)
        { Console.Write($"  {label}: "); return Console.ReadLine() ?? ""; }

        static string AskDept()
        {
            Console.WriteLine("  Departments: " + string.Join(", ", DataStore.Departments.Select(d => d.Name)));
            Console.Write("  Department: ");
            return Console.ReadLine() ?? "";
        }
    }

    static class StringExt
    {
        public static string Or(this string s, string fallback) =>
            string.IsNullOrWhiteSpace(s) ? fallback : s;
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  EXPORTER
    // ═══════════════════════════════════════════════════════════════════════════

    static class Exporter
    {
        public static string EmployeesCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,Name,Department,Role,Salary,YearsOfExperience,HireDate,IsActive,Skills");
            foreach (var e in DataStore.Employees)
                sb.AppendLine($"{e.Id},\"{e.Name}\",{e.Department},\"{e.Role}\"," +
                              $"{e.Salary},{e.YearsOfExperience},{e.HireDate:yyyy-MM-dd}," +
                              $"{e.IsActive},\"{string.Join('|', e.Skills)}\"");
            return sb.ToString();
        }

        public static string PerformanceCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("EmployeeId,EmployeeName,Year,Rating,Notes");
            var joined = DataStore.PerformanceRecords
                .Join(DataStore.Employees, p => p.EmployeeId, e => e.Id,
                      (p, e) => new { e.Id, e.Name, p.Year, p.Rating, p.Notes })
                .OrderBy(x => x.Name).ThenBy(x => x.Year);
            foreach (var r in joined)
                sb.AppendLine($"{r.Id},\"{r.Name}\",{r.Year},{r.Rating:F1},\"{r.Notes}\"");
            return sb.ToString();
        }

        public static string Save(string content, string filename)
        {
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop), filename);
            File.WriteAllText(path, content);
            return path;
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  UI HELPERS
    // ═══════════════════════════════════════════════════════════════════════════

    static class UI
    {
        const int W = 94;

        public static void Header(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{new string('═', W)}");
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('═', W));
            Console.ResetColor();
        }

        public static void Sub(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  ┌─ {text}");
            Console.ResetColor();
        }

        public static void Info(string msg)
        { Console.ForegroundColor = ConsoleColor.DarkCyan; Console.WriteLine($"  ℹ  {msg}"); Console.ResetColor(); }

        public static void Ok(string msg)
        { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"  ✓  {msg}"); Console.ResetColor(); }

        public static void Err(string msg)
        { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"  ✗  {msg}"); Console.ResetColor(); }

        public static void EmpRow(Employee e)
        {
            Console.ForegroundColor = e.IsActive ? ConsoleColor.White : ConsoleColor.DarkGray;
            Console.WriteLine($"  {e}");
            Console.ResetColor();
        }

        public static void THead(params (string Label, int Width)[] cols)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("  ");
            foreach (var (l, w) in cols) Console.Write(l.PadRight(w));
            Console.WriteLine();
            Console.Write("  ");
            foreach (var (_, w) in cols) Console.Write(new string('─', w));
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Banner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════════════════════╗
  ║       C# LINQ Employee Management System  v2.0                      ║
  ║   Filter · Group · Join · Aggregate · Set Ops · CRUD · Export       ║
  ╚══════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to return to menu...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  SCREENS
    // ═══════════════════════════════════════════════════════════════════════════

    static class Screens
    {
        public static void ViewAll()
        {
            UI.Header("ALL EMPLOYEES");
            UI.THead(("ID", 6), ("Name", 24), ("Department", 16), ("Role", 24), ("Salary", 12), ("Exp", 5), ("Status", 9));
            foreach (var e in Queries.All()) UI.EmpRow(e);
            UI.Info($"{DataStore.Employees.Count} total  |  {DataStore.Employees.Count(e => e.IsActive)} active  |  {DataStore.Employees.Count(e => !e.IsActive)} inactive");
        }

        public static void FilterSort()
        {
            UI.Header("FILTER & SORT");
            Console.WriteLine("  [1] By department    [2] High earners    [3] Recent hires");
            Console.WriteLine("  [4] Search           [5] Active only     [6] Skills filter");
            Console.Write("\n  Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("  Department: "); var d = Console.ReadLine()!;
                    UI.Sub($"Employees in {d}");
                    foreach (var e in Queries.ByDepartment(d)) UI.EmpRow(e);
                    break;
                case "2":
                    Console.Write("  Min salary: $"); var t = decimal.Parse(Console.ReadLine()!);
                    UI.Sub($"Earning > ${t:N0}");
                    foreach (var e in Queries.HighEarners(t)) UI.EmpRow(e);
                    break;
                case "3":
                    Console.Write("  Within how many years? "); var y = int.Parse(Console.ReadLine()!);
                    UI.Sub($"Hired within {y} year(s)");
                    foreach (var e in Queries.RecentHires(y))
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  {e.Name,-24} Hired: {e.HireDate:MMM dd, yyyy}  {e.Role}");
                        Console.ResetColor();
                    }
                    break;
                case "4":
                    Console.Write("  Search term: "); var term = Console.ReadLine()!;
                    UI.Sub($"Results for '{term}'");
                    var hits = Queries.Search(term).ToList();
                    if (!hits.Any()) UI.Info("No results."); else foreach (var e in hits) UI.EmpRow(e);
                    break;
                case "5":
                    UI.Sub("Active only (sorted by salary desc)");
                    foreach (var e in DataStore.Employees.Where(e => e.IsActive).OrderByDescending(e => e.Salary))
                        UI.EmpRow(e);
                    break;
                case "6":
                    Console.Write("  Skill to find (e.g. SQL): "); var sk = Console.ReadLine()!;
                    UI.Sub($"Employees with skill '{sk}'");
                    var skilled = DataStore.Employees
                        .Where(e => e.Skills.Any(s => s.Contains(sk, StringComparison.OrdinalIgnoreCase)));
                    foreach (var e in skilled) UI.EmpRow(e);
                    break;
            }
        }

        public static void DeptSummary()
        {
            UI.Header("DEPARTMENT SUMMARY");
            UI.THead(("Dept", 16), ("Location", 14), ("Manager", 22), ("Count", 7), ("Avg Sal", 11), ("Payroll", 13), ("Budget", 13), ("Status", 10));
            foreach (var d in Queries.BudgetReport())
            {
                Console.ForegroundColor = d.IsOverBudget ? ConsoleColor.Red : ConsoleColor.White;
                Console.WriteLine($"  {d.Name,-16}{d.Location,-14}{d.Manager,-22}" +
                                  $"{d.Headcount,7}{d.ActualPayroll / Math.Max((int)d.Headcount, 1),11:C0}" +
                                  $"{d.ActualPayroll,13:C0}{d.Budget,13:C0}" +
                                  $"  {(d.IsOverBudget ? "⚠ OVER" : "✓ OK")}");
                Console.ResetColor();
            }

            UI.Sub("Per-Department Salary Stats");
            foreach (var dept in DataStore.Departments)
            {
                var s = Queries.SalaryStats(dept.Name);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  {dept.Name,-16} Count:{s.Count,3}  Avg:{s.Avg,10:C0}  Min:{s.Min,10:C0}  Max:{s.Max,10:C0}");
                Console.ResetColor();
            }
        }

        public static void AdvancedLinq()
        {
            UI.Header("ADVANCED LINQ");
            Console.WriteLine("  [1] Salary percentiles          [2] Above dept average (correlated subquery)");
            Console.WriteLine("  [3] Salary leaderboard (Zip)    [4] Skill roster (SelectMany)");
            Console.WriteLine("  [5] Set operations on skills    [6] Pagination (Skip/Take)");
            Console.WriteLine("  [7] Full profile (multi-join + let) [8] Left join (employees + reviews)");
            Console.Write("\n  Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    UI.Sub("Salary Percentiles");
                    UI.THead(("Name", 24), ("Department", 16), ("Salary", 12), ("Percentile %", 14));
                    foreach (var x in Queries.SalaryPercentiles())
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  {x.Name,-24}{x.Department,-16}{x.Salary,12:C0}{x.Percentile,12:F1}%");
                        Console.ResetColor();
                    }
                    break;

                case "2":
                    UI.Sub("Earning Above Their Department Average");
                    UI.THead(("Name", 24), ("Dept", 16), ("Salary", 12), ("Dept Avg", 12), ("Δ", 12));
                    foreach (var x in Queries.AboveDeptAverage())
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  {x.Name,-24}{x.Department,-16}{x.Salary,12:C0}{x.DeptAvg,12:C0}{x.Delta,12:C0}");
                        Console.ResetColor();
                    }
                    break;

                case "3":
                    UI.Sub("Salary Leaderboard (Zip)");
                    foreach (var line in Queries.SalaryLeaderboard())
                    { Console.ForegroundColor = ConsoleColor.White; Console.WriteLine($"  {line}"); Console.ResetColor(); }
                    break;

                case "4":
                    UI.Sub("Skill Roster (SelectMany — all skills flattened)");
                    string? lastSk = null;
                    foreach (var x in Queries.SkillRoster())
                    {
                        if (x.Skill != lastSk)
                        { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"\n  [{x.Skill}]"); lastSk = x.Skill; }
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"    → {x.Name} ({x.Department})");
                        Console.ResetColor();
                    }
                    break;

                case "5":
                    UI.Sub("Set Operations on Employee Skills");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n  INTERSECT — Skills shared by Engineering & Finance:");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("  " + string.Join(", ", Queries.SharedSkills("Engineering", "Finance")));

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n  EXCEPT — Skills unique to Engineering:");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("  " + string.Join(", ", Queries.UniqueSkillsFor("Engineering")));

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n  UNION — All unique company skills:");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("  " + string.Join(", ", Queries.AllSkills()));
                    Console.ResetColor();
                    break;

                case "6":
                    Console.Write("  Page size: "); int sz = int.Parse(Console.ReadLine()!);
                    Console.Write("  Page #: "); int pg = int.Parse(Console.ReadLine()!);
                    var (items, tot) = Queries.Paginate(pg, sz);
                    UI.Sub($"Page {pg} of {tot}  (size={sz})");
                    foreach (var e in items) UI.EmpRow(e);
                    break;

                case "7":
                    UI.Sub("Full Employee Profile  (Employee ⋈ Department ⋈ Latest Review)");
                    UI.THead(("Name", 24), ("Role", 22), ("Location", 14), ("Manager", 22), ("Rating", 8), ("Year", 6));
                    foreach (var x in Queries.FullProfile())
                    {
                        string rt = x.LatestRating != null ? $"{x.LatestRating:F1} ★" : "N/A";
                        string yr = x.RatingYear != null ? $"{x.RatingYear}" : "";
                        Console.ForegroundColor = x.IsActive ? ConsoleColor.White : ConsoleColor.DarkGray;
                        Console.WriteLine($"  {x.Name,-24}{x.Role,-22}{x.Location,-14}{x.Manager,-22}{rt,8}{yr,6}");
                        Console.ResetColor();
                    }
                    break;

                case "8":
                    UI.Sub("Left Join — Employees with optional performance records");
                    UI.THead(("Name", 24), ("Department", 16), ("Year", 8), ("Rating", 8));
                    string? lastN = null;
                    foreach (var x in Queries.LeftJoinPerf())
                    {
                        bool first = x.Name != lastN;
                        Console.ForegroundColor = first ? ConsoleColor.Yellow : ConsoleColor.DarkGray;
                        Console.Write($"  {(first ? (string)x.Name : ""),-24}{(first ? (string)x.Department : ""),-16}");
                        lastN = x.Name;
                        Console.ForegroundColor = ConsoleColor.White;
                        string yr = x.Year != null ? $"{x.Year}" : "-";
                        string rt = x.Rating != null ? $"{x.Rating:F1}" : "-";
                        Console.WriteLine($"{yr,8}{rt,8}");
                        Console.ResetColor();
                    }
                    break;
            }
        }

        public static void Performance()
        {
            UI.Header("PERFORMANCE REVIEWS");
            Console.WriteLine("  [1] Leaderboard   [2] Reviews for an employee   [3] Year summary");
            Console.Write("\n  Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    UI.Sub("Performance Leaderboard");
                    UI.THead(("Rank", 6), ("Employee", 24), ("Department", 16), ("Avg Rating", 12), ("Reviews", 9));
                    int rank = 1;
                    foreach (var x in Queries.PerfLeaderboard())
                    {
                        Console.ForegroundColor = rank <= 3 ? ConsoleColor.Yellow : ConsoleColor.White;
                        Console.WriteLine($"  #{rank,-5}{x.Employee,-24}{x.Department,-16}{x.AvgRating,10:F2} ★{x.Reviews,7}");
                        Console.ResetColor(); rank++;
                    }
                    break;

                case "2":
                    Console.Write("  Employee name (partial OK): ");
                    var name = Console.ReadLine()!;
                    var emps = Queries.Search(name).ToList();
                    if (!emps.Any()) { UI.Err("Not found."); break; }
                    var emp = emps[0];
                    UI.Sub($"Reviews for {emp.Name}");
                    var revs = DataStore.PerformanceRecords
                        .Where(p => p.EmployeeId == emp.Id).OrderBy(p => p.Year);
                    if (!revs.Any()) UI.Info("No reviews on record.");
                    foreach (var r in revs)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  {r.Year}  {r.Rating:F1} ★   {r.Notes}");
                        Console.ResetColor();
                    }
                    break;

                case "3":
                    Console.Write("  Year: "); int yr = int.Parse(Console.ReadLine()!);
                    UI.Sub($"Year {yr} Summary");
                    var yRecords = DataStore.PerformanceRecords
                        .Where(p => p.Year == yr)
                        .Join(DataStore.Employees, p => p.EmployeeId, e => e.Id,
                              (p, e) => new { e.Name, e.Department, p.Rating })
                        .OrderByDescending(x => x.Rating);
                    foreach (var x in yRecords)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  {x.Name,-24}{x.Department,-16}{x.Rating:F1} ★");
                        Console.ResetColor();
                    }
                    break;
            }
        }

        public static void CrudMenu()
        {
            UI.Header("MANAGE EMPLOYEES (CRUD)");
            Console.WriteLine("  [1] Add employee          [2] Update employee");
            Console.WriteLine("  [3] Deactivate/Reactivate [4] Delete employee");
            Console.WriteLine("  [5] Add performance review");
            Console.Write("\n  Choice: ");
            switch (Console.ReadLine())
            {
                case "1": CrudManager.Add(); break;
                case "2": CrudManager.Update(); break;
                case "3": CrudManager.Toggle(); break;
                case "4": CrudManager.Delete(); break;
                case "5": CrudManager.AddReview(); break;
            }
        }

        public static void ExportMenu()
        {
            UI.Header("EXPORT TO CSV");
            Console.WriteLine("  [1] Export employees        [2] Export performance records");
            Console.Write("\n  Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    string p1 = Exporter.Save(Exporter.EmployeesCsv(), "employees_export.csv");
                    UI.Ok($"Saved → {p1}"); break;
                case "2":
                    string p2 = Exporter.Save(Exporter.PerformanceCsv(), "performance_export.csv");
                    UI.Ok($"Saved → {p2}"); break;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ENTRY POINT
    // ═══════════════════════════════════════════════════════════════════════════

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                UI.Banner();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(@"
  ┌──────────────────────────────────────────┐
  │  [1]  View all employees                 │
  │  [2]  Filter & sort                      │
  │  [3]  Department summary & budget        │
  │  [4]  Advanced LINQ queries              │
  │  [5]  Performance reviews                │
  │  [6]  Manage employees (CRUD)            │
  │  [7]  Export to CSV                      │
  │  [0]  Exit                               │
  └──────────────────────────────────────────┘");
                Console.ResetColor();
                Console.Write("  Select: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": Screens.ViewAll(); break;
                    case "2": Screens.FilterSort(); break;
                    case "3": Screens.DeptSummary(); break;
                    case "4": Screens.AdvancedLinq(); break;
                    case "5": Screens.Performance(); break;
                    case "6": Screens.CrudMenu(); break;
                    case "7": Screens.ExportMenu(); break;
                    case "0": running = false; break;
                    default: UI.Err("Invalid option."); break;
                }

                if (running) UI.Pause();
            }

            UI.Ok("Goodbye!");
        }
    }
}
