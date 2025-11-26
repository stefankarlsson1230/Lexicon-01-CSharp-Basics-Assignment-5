
Dictionary<DayOfWeek, int> weekDays = new()
{
    { DayOfWeek.Monday, 0 },
    { DayOfWeek.Tuesday, 0 },
    { DayOfWeek.Wednesday, 0 },
    { DayOfWeek.Thursday, 0 },
    { DayOfWeek.Friday, 0 },
    { DayOfWeek.Saturday, 0 },
    { DayOfWeek.Sunday, 0 }
};


// Choose the 2000 - 2399 for my 400 year cycle
DateTime firstDayOfYear;

for(int year = 2000; year <= 2399; year++)
{
    firstDayOfYear = new DateTime(year, 1, 1);
    weekDays[firstDayOfYear.DayOfWeek]++;
}


// Presenting the result in sorted order
int max = 0, min = 1000;


foreach(var item in weekDays)
{
    if (item.Value > max) max = item.Value;
    if (item.Value < min) min = item.Value;
}


for (int i = max; i >= min; i--)
{
    foreach(var item in weekDays)
    {
        if (item.Value == i) Console.WriteLine($"  {item.Key, -10} {item.Value}");
    }
}



