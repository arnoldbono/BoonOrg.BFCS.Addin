// (c) 2016, 2017 Roland Boon

using System;

namespace Bfcs.Expressions.Domain
{
	/// <summary>
	/// Conversion helps to convert a string into a double.
	/// </summary>
	public static class Conversion
	{
		public static bool StringToDouble(string s, out double d, out uint pos)
		{
			d = 0.0;
			pos = 0;

			bool ok = true;
			char sign = '\0';
			char powerSign = '\0';
			int power = 0;
			int preDotPower = 0;
			int postDotPower = 0;
			ulong preDot = 0;
			ulong postDot = 0;
			bool hasDot = false;
			bool hasPower = false;
			bool processing = false;
			bool done = false;
			double tmp = 0.0;

			for (int i = 0; ; ++i)
			{
				if (i == s.Length)
				{
					pos = (uint)i;
					break;
				}
				int c = (int)s[i];
				switch (c)
				{
					case ' ':
						done = processing;
						break;

					case '+':
					case '-':
						if (hasPower)
						{
							if (powerSign == 0)
							{
								powerSign = (char)c;
							}
							else
							{
								done = true;
							}
						}
						else 
						{
							if ((preDot == 0) && (sign == 0))
							{
								sign = (char)c;
							}
							else
							{
								done = true;
							}
						}
						break;

					case '.' :
					case ',' :
						if (hasDot)
						{
							done = true;
						}
						else
						{
							hasDot = true;
						}
						break;

					case 'e' :
					case 'E' :
						if (hasPower)
						{
							done = true;
						}
						else
						{
							hasPower = true;
						}
						break;

					default :
						if (!Char.IsDigit((char)c))
						{
							done = true;
							break;
						}
						processing = true;
						c -= (int)'0';
						if (hasPower)
						{
							power = power * 10 + c;
						}
						else if (hasDot)
						{
							--postDotPower;
							postDot = postDot * 10 + (ulong)c;
						}
						else
						{
							if (preDot != 0)
							{
								++preDotPower;
							}
							preDot = preDot * 10 + (ulong)c;
						}
						break;
				}
				if (done)
				{
					pos = (uint)i;
					break;
				}
			}
			if (processing)
			{
				if ((power != 0) && (powerSign == '-'))
				{
					power = -power;
				}
				ok = (power + preDotPower <= 100)
					&& ((preDotPower != 0) || (power + postDotPower >= -100));
				if (ok)
				{
					tmp = (double)preDot;
					if (postDot != 0)
					{
						tmp += (double)postDot * Math.Pow(10.0, (double)postDotPower);
					}
					if (tmp != 0.0)
					{
						if (power != 0)
						{
							tmp *= Math.Pow(10.0, (double)power);
						}
						/* PRE: tmp > 0.0 */
						if (sign == '-')
						{
							tmp *= -1.0;
						}
					}
				}
				if (ok)
				{
					d = tmp;
				}
			}
			else
			{
				ok = false;
			}
			return ok;
		}
	}
}
