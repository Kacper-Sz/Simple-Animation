using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace zajecia
{
	internal class SaveLoad
	{
		// jedno to string 2 razy
		// drugie to string i member
		// deskrypcja i wartosc 
		// deskrypcja i typ

		Dictionary<string, MemberInfo> dicMem = new Dictionary<string, MemberInfo>();
		Dictionary<string, string> dicField = new Dictionary<string, string>();
		public void PrepareAll(object obiekt)
		{
			// na samym poczatku t.name to bedei nazwa kalsy
			Type t = obiekt.GetType();
			MemberInfo[] members = t.GetMembers(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			dicField.Clear(); //to sa slowniki
			dicMem.Clear();

			foreach (MemberInfo mem in members)
			{
				object[] attributes = mem.GetCustomAttributes(true);

				if (attributes.Length != 0 && mem.MemberType.ToString() == "Field")
				{
					string key = "";
					foreach (object attribute in attributes)
					{
						DescriptionAttribute da = attribute as DescriptionAttribute;
						if (da != null)
						{
							key = da.Description;
						}

						object o = mem.ReflectedType.GetField(mem.Name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public).GetValue(obiekt);

						if (o != null)
						{
							dicField.Add(key, o.ToString());
						}
						else
						{
							// klucz wartosc
							dicField.Add(key, "");
						}
						// klucz i typ
						dicMem.Add(key, mem);
					}

				}
			}
		}


		public void Save(StreamWriter fileStream, object t)
		{
			// najpierw zapisuje typ kalsy
			fileStream.WriteLine(t.GetType().Name);
			
			PrepareAll(t);
			foreach (var item in dicField.Keys)
			{
				fileStream.WriteLine(item+"# "+ dicField[item]);
			}
			fileStream.WriteLine("End");

			
		}

		public void Load(StreamReader fileRead, object t)
		{
			PrepareAll(t);
			string line = "";
			MemberInfo memB;
			while(!fileRead.EndOfStream && (line = fileRead.ReadLine()) != "End")
			{
				line = line.Replace("# ", "#");
				string[] strTab = line.Split('#');

				if (dicField.ContainsKey(strTab[0]))
				{
					memB = dicMem[strTab[0]];

					string ww = memB.ReflectedType.GetField(memB.Name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public).FieldType.Name;
					switch (ww)
					{
						case "string":
						case "String":
							memB.ReflectedType.GetField(memB.Name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)?.SetValue(t, strTab[1]);
							break;
						case "int":
						case "Int32":
							memB.ReflectedType.GetField(memB.Name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)?.SetValue(t, Convert.ToInt32(strTab[1]));
							break;
						case "Color":
							// var kolor = strTab[1];
							// Color [A=255, R=248, G=219, B=156]
							var kolor = strTab[1].Split('=', ',', ']');
							// kolor[0]: "Color [A" kolor[1]: "255" kolor[2]: " R" kolor[3]: "248" kolor[4]:
							// " G" kolor[5]: "219" kolor[6]: " B" kolor[7]: "156" kolor[8]: ""

							int a = int.Parse(kolor[1]);
							int r = int.Parse(kolor[3]);
							int g = int.Parse(kolor[5]);
							int b = int.Parse(kolor[7]);
							Color c = Color.FromArgb(a, r, g, b);


							memB.ReflectedType.GetField(memB.Name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)?.SetValue(t, c);
							break;
					}
				}
			}
		}
	}
}

// przy zapisie najepierw przygotuj pola od t
// i dla kazdego obiektu sa

//pobrac nazwe klasy