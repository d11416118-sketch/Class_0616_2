using System;

public class Student
{
	public string[] Names;
	public static string[] Names = new string[3] { "AAA", "BBB", "CCC" };
	public Student(int size)
	{
		//this.Name = name ;
		//this.Mid = m;
		//this.Final = f;

		Names = new string[size];
		for(int i = 0 ; i < size ; i++)
		{
			Names[i] = "AAA" ;
		}
	}
	public string this[int pos]
	{
		get
		{
			return this.Names[pos];
		}
		set
		{
			this.Names[pos] = value;
		}
	}



}
