// See https://aka.ms/new-console-template for more information
using _16thOct_T7LINQQueries.Models;

Console.WriteLine("Hello, World!");


List<Employee> employees = new List<Employee>
{
    new Employee { Id = 1, Name = "John", Salary = 60000, DepartmentId = 1 },
            new Employee { Id = 2, Name = "Sarah", Salary = 50000, DepartmentId = 2 },
            new Employee { Id = 3, Name = "Steve", Salary = 70000, DepartmentId = 1 },
            new Employee { Id = 4, Name = "Anna", Salary = 80000, DepartmentId = 3 },
            new Employee { Id = 5, Name = "Mike", Salary = 65000, DepartmentId = 3 },
            new Employee { Id = 6, Name = "John", Salary = 60000, DepartmentId = 1 } // Duplicate name
};

List<Department> departments = new List<Department>
{
     new Department { DepartmentId = 1, DepartmentName = "IT" },
     new Department { DepartmentId = 2, DepartmentName = "HR" },
     new Department { DepartmentId = 3, DepartmentName = "Finance" }
};

Console.WriteLine("---------------------- Queris of Linq ------------------------------------");

// 1. Filtering data

Console.WriteLine("Employees whose salary is greater than 60000");

var query1Result = employees.Where(e => e.Salary > 60000);
foreach (var item in query1Result)
{
    Console.WriteLine(item);
}

// 2. Projection (select)

Console.WriteLine("Display only employees name and salaries (anonymous type output)");

var query2Result = employees.Select(e => new { e.Name, e.Salary });

foreach (var item in query2Result)
{
    Console.WriteLine($"Name: {item.Name}, Salary: {item.Salary}");
}

//3. Sorting (orderBy, orderByDesc)
Console.WriteLine("\n3A. Employees Sorted by Name (Ascending):");

var sortedByName = employees.OrderBy(e => e.Name);
foreach (var emp in sortedByName)
{
    Console.WriteLine($"   {emp.Name} - ${emp.Salary}");
}

Console.WriteLine("\n3B. Employees Sorted by Salary (Descending):");
var sortedBySalaryDesc = employees.OrderByDescending(e => e.Salary);
foreach (var emp in sortedBySalaryDesc)
{
    Console.WriteLine($"   {emp.Name} - ${emp.Salary}");
}


// 4. Grouping (GroupBy)

Console.WriteLine("\n4. Employees Grouped by Department:");

var employeesDepartment = employees.GroupBy(e => e.DepartmentId);

foreach (var group in employeesDepartment)
{
    Console.WriteLine($"Department ID: {group.Key}");
    foreach (var emp in group)
    {
        Console.WriteLine($"     - {emp.Name}");
    }
}

// 5. Joining Collections (Join & GroupJoin)
Console.WriteLine("\n5A. Inner Join - Employees with Department Names:");

var joinQuery = employees.Join(
        departments,
        emp => emp.DepartmentId,
        dep => dep.DepartmentId,
        (emp, dep) => new { emp.Name, dep.DepartmentName }

   );

foreach (var item in joinQuery)
{
    Console.WriteLine($"   {item.Name} - {item.DepartmentName}");
}

Console.WriteLine("\n5B. Group Join - Departments with their Employees:");

var groupJoinQuery = departments.GroupJoin(
    employees,
    dep => dep.DepartmentId,
    emp => emp.DepartmentId,
    (dep, emp) => new { dep.DepartmentName, Employees = emp }

    );

foreach (var deptGroup in groupJoinQuery)
{
    Console.WriteLine($"   {deptGroup.DepartmentName} Department:");
    foreach (var emp in deptGroup.Employees)
    {
        Console.WriteLine($"     - {emp.Name}");
    }
}




// 6. Distinct Elements (Distinct)
Console.WriteLine("\n6. Distinct Employee Names:");

var distinctNames = employees.Select(e => e.Name).Distinct();
foreach (var name in distinctNames)
{
    Console.WriteLine($"   {name}");
}


// 7. Pagination (Skip, Take)
Console.WriteLine("\n7. Pagination - 2nd Page (2 employees per page):");

var secondPage = employees.OrderBy(e => e.Id).Skip(2).Take(2);
foreach (var emp in secondPage)
{
    Console.WriteLine($"   {emp.Name} - ${emp.Salary} - Dept: {emp.DepartmentId}");
}