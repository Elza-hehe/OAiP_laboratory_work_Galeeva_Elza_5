//Задание №2 – 11. В морской навигации координаты точки измеряются
//в градусах и минутах широты и долготы. Один градус равен 60 минутам (ранее
//минуту делили на 60 секунд, но сейчас минуту делят на обычные десятичные
//доли). Долгота измеряется от 0 до 180°восточнее (E) или западнее (W)
//Гринвича. Широта принимает значения от 0 до 90°севернее (N) или южнее (S)
//экватора. Создать класс Koord, включающий следующие три поля: типа int для
//числа градусов, типа float для числа минут и типа char для указания
//направления (N, S, W или E). Объект этого класса может содержать значение
//как широты, так и долготы. Предусмотреть ввод координат точки, указания
//полушария для указанной точки, вычисления расстояния между двумя
//точками. Учитывать, что по широте 1°равен 111 км, а по долготе 1°равен 111
//км * cos(широты).

using System;
namespace elzaLab5_2;
public class GeoCoordinate
{
    private int degrees;   
    private float minutes;  
    private char direction;   

    public GeoCoordinate(int degrees, float minutes, char direction)
    {
        if (direction == 'N' || direction == 'S' || direction == 'E' || direction == 'W')
        {
            this.direction = direction;

            if (direction == 'N' || direction == 'S')
            {
                if (degrees >= 0 && degrees <= 90)
                    this.degrees = degrees;
                else
                {
                    this.degrees = 0;
                    Console.WriteLine("Ошибка: градусы широты должны быть от 0 до 90");
                }
            }
            else if (direction == 'E' || direction == 'W')
            {
                if (degrees >= 0 && degrees <= 180)
                    this.degrees = degrees;
                else
                {
                    this.degrees = 0;
                    Console.WriteLine("Ошибка: градусы долготы должны быть от 0 до 180");
                }
            }
        }
        else
        {
            this.direction = 'N';
            Console.WriteLine("Ошибка: направление должно быть N, S, E или W");
        }

        if (minutes >= 0 && minutes < 60)
            this.minutes = minutes;
        else
        {
            this.minutes = 0;
            Console.WriteLine("Ошибка: минуты должны быть от 0 до 60");
        }
    }

    public double ToDecimal()
    {
        double decimalDegrees = degrees + (minutes / 60.0);

        if (direction == 'S' || direction == 'W')
            decimalDegrees = -decimalDegrees;

        return decimalDegrees;
    }

    public bool IsValid()
    {
        if (direction != 'N' && direction != 'S' && direction != 'E' && direction != 'W')
            return false;

        if (minutes < 0 || minutes >= 60)
            return false;

        if (direction == 'N' || direction == 'S')
        {
            if (degrees < 0 || degrees > 90)
                return false;
        }
        else if (direction == 'E' || direction == 'W')
        {
            if (degrees < 0 || degrees > 180)
                return false;
        }

        return true;
    }

    public static double CalculateDistance(GeoCoordinate lat1, GeoCoordinate lon1,
                                           GeoCoordinate lat2, GeoCoordinate lon2)
    {
        if (!lat1.IsValid() || !lon1.IsValid() || !lat2.IsValid() || !lon2.IsValid())
        {
            Console.WriteLine("ошибка: вы ввели некорректные координаты!!");
            return -1;
        }

        double lat1Dec = lat1.ToDecimal();
        double lon1Dec = lon1.ToDecimal();
        double lat2Dec = lat2.ToDecimal();
        double lon2Dec = lon2.ToDecimal();

        double latRad1 = lat1Dec * Math.PI / 180.0;
        double latRad2 = lat2Dec * Math.PI / 180.0;

        double dLat = Math.Abs(lat2Dec - lat1Dec);
        double dLon = Math.Abs(lon2Dec - lon1Dec);

        double distanceLat = dLat * 111.0;
        double avgLatRad = (latRad1 + latRad2) / 2.0;
        double distanceLon = dLon * 111.0 * Math.Cos(avgLatRad);

        double distance = Math.Sqrt(Math.Pow(distanceLat, 2) + Math.Pow(distanceLon, 2));

        return distance;
    }

    public override string ToString()
    {
        return $"{degrees}°{minutes:F1}'{direction}";
    }

    public int Degrees
    {
        get { return degrees; }
        set
        {
            if (direction == 'N' || direction == 'S')
            {
                if (value >= 0 && value <= 90)
                    degrees = value;
            }
            else if (direction == 'E' || direction == 'W')
            {
                if (value >= 0 && value <= 180)
                    degrees = value;
            }
        }
    }

    public float Minutes
    {
        get { return minutes; }
        set
        {
            if (value >= 0 && value < 60)
                minutes = value;
        }
    }

    public char Direction
    {
        get { return direction; }
        set
        {
            if (value == 'N' || value == 'S' || value == 'E' || value == 'W')
                direction = value;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("координаты Казани");
        GeoCoordinate kazanLat = new GeoCoordinate(55, 47.0f, 'N');   
        GeoCoordinate kazanLon = new GeoCoordinate(49, 6.0f, 'E');   

        Console.WriteLine($"широта Казани: {kazanLat}");
        Console.WriteLine($"долгота Казани: {kazanLon}");
        Console.WriteLine($"в десятичных градусах: {kazanLat.ToDecimal():F4} градусов, {kazanLon.ToDecimal():F4} градусов");
        Console.WriteLine($"корректность: {kazanLat.IsValid()} и {kazanLon.IsValid()}");
        Console.WriteLine();

        Console.WriteLine("координаты Нижнекамска");
        GeoCoordinate nkLat = new GeoCoordinate(55, 38.0f, 'N');      
        GeoCoordinate nkLon = new GeoCoordinate(51, 48.0f, 'E');    

        Console.WriteLine($"широта Нижнекамска: {nkLat}");
        Console.WriteLine($"долгота Нижнекамска: {nkLon}");
        Console.WriteLine($"в десятичных градусах: {nkLat.ToDecimal():F4} градусов, {nkLon.ToDecimal():F4} градусов");
        Console.WriteLine($"корректность: {nkLat.IsValid()} и {nkLon.IsValid()}");
        Console.WriteLine();
        Console.WriteLine("расстояние между Казанью и Нижнекамском: ");
        double distance = GeoCoordinate.CalculateDistance(kazanLat, kazanLon, nkLat, nkLon);
        Console.WriteLine($"расстояние: {distance:F2} км");

        Console.WriteLine($"реальное расстояние примерно 225 км");
        Console.WriteLine($"погрешность: примерно {Math.Abs(distance - 225):F2} километров");
        Console.WriteLine();

        Console.WriteLine("проверка некорректных данных");
        GeoCoordinate wrongCoord1 = new GeoCoordinate(100, 70.0f, 'N'); 
        GeoCoordinate wrongCoord2 = new GeoCoordinate(50, 30.0f, 'X'); 

        Console.WriteLine($"координата 1 (это некорректные градусы): {wrongCoord1}");
        Console.WriteLine($"координата 2 (это некорректное направление): {wrongCoord2}");
        Console.WriteLine($"корректность 1: {wrongCoord1.IsValid()}");
        Console.WriteLine($"корректность 2: {wrongCoord2.IsValid()}");
        Console.WriteLine();

        Console.WriteLine("изменение свойств координаты ");
        GeoCoordinate testCoord = new GeoCoordinate(45, 30.5f, 'N');
        Console.WriteLine($"исходная координата: {testCoord}");

        testCoord.Degrees = 46;
        testCoord.Minutes = 15.3f;
        Console.WriteLine($"после изменения: {testCoord}");
        Console.WriteLine($"в десятичных градусах: {testCoord.ToDecimal():F4} градусов");
    }
}