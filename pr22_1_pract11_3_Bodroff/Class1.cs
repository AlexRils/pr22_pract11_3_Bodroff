using System;

class Robot
{


	private int kollife;

	public int getlife(int a)
	{
		kollife = a;
		return kollife;
	}


	public int min(int a)//метод, определяющий изменение количества жизней робота
	{
		kollife = a;
		kollife = (int)kollife / 2;

		return kollife;
	}

    public int five(int a)
    {
        a = a / 2;
		return a;
    }

	public int three(int a)
    {
		a = a / 100 * 70;
	    return a;
    }

}
