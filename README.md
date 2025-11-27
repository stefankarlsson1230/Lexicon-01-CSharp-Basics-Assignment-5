# C# Basic Assignment 5 - Starting day of the year

The year starts with one of the weekdays (big surprise there). But witch one is the
most common one that the starts with?

Due to leap years the stating day don't go around in nice lope of 7 years. It has as a
matter of fact a cycle of 400 years before it starts over again.

*Despite that the 146 097 days in the 400 years cycle is evenly dividable with 7 the starting day is evenly
distributed among the years.
Each day should statistical appear 57.1428 times so it will be at least one of the weekdays will occur 58
times during the 400 year period. (Spoiler alert: there are more than one day that don't have 57 appearances)*

## Requirements
- Calculate the number of times each weekday is the stating day of a year and
present the result.

## Optional
- Sort the result and present them in order of appearance.

## My Comments
Thanks to the DateTime.DayOfWeek property, this assignment was rather simple. I checked
the weekday of the first of january for every year between 2000 and 2399 (400 years) 
and collected and counted them in a Dictionary<DayOfWeek, int>. My sorting of the 
result was a bit messy, since a dictionary can't be sorted on the value part. 
I choose to find the max and min values and then printing the results while looping 
through this interval.

When checking with ChatGPT for improvements, it did suggets using LINQ in the following
way:
```
	foreach (var item in weekDays.OrderByDescending(item => item.value))
	{
		Console.WriteLine($"{item.Key,-10} {item.Value}");
	}
```
This would have been slicker, but since I dind't see this solution, I keep my simpler 
version.

My results below.

![results](weekdays.PNG)
