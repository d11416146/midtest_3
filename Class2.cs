using System;
using System.Reflection;

public class Strdent
{
	private string Name;
	private Test Score;
	private static int Count;

	public Student(string n,int m,int f)
	{
		Name = n;
		Score = new Test(m, f);
		Count++;
	}
	public string GetStudentInfo()
	{
		string str = "";
		str = "\n 第:" + []+"位學生";
		str += "\n 學生姓名:" + [];
		str += "\n 學生期中考試" + [];
        str += "\n 學生期末考試" + [];
		return str;
    }
}
