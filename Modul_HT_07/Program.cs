using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Умный до");
        CommandDemo();

        Console.WriteLine("Напитки");
        TemplateDemo();

        Console.WriteLine("Чат");
        MediatorDemo();

        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }

    static void CommandDemo()
    {
        Light light = new Light();
        Door door = new Door();
        Thermostat thermo = new Thermostat();

        RemoteControl remote = new RemoteControl();

        remote.Press(new LightOnCommand(light));
        remote.Press(new DoorOpenCommand(door));
        remote.Press(new TempUpCommand(thermo));

        Console.WriteLine("отмена последней команды:");
        remote.Undo();
    }

    interface ICommand
    {
        void Execute();
        void Undo();
    }

    class Light
    {
        public void On() { Console.WriteLine("свет включен"); }
        public void Off() { Console.WriteLine("свет выключен"); }
    }

    class Door
    {
        public void Open() { Console.WriteLine("дверь открыта"); }
        public void Close() { Console.WriteLine("дверь закрыта"); }
    }

    class Thermostat
    {
        int temp = 20;
        public void Increase()
        {
            temp++;
            Console.WriteLine("температура: " + temp);
        }
        public void Decrease()
        {
            temp--;
            Console.WriteLine("температура: " + temp);
        }
    }

    class LightOnCommand : ICommand
    {
        Light light;
        public LightOnCommand(Light l) { light = l; }
        public void Execute() { light.On(); }
        public void Undo() { light.Off(); }
    }

    class DoorOpenCommand : ICommand
    {
        Door door;
        public DoorOpenCommand(Door d) { door = d; }
        public void Execute() { door.Open(); }
        public void Undo() { door.Close(); }
    }

    class TempUpCommand : ICommand
    {
        Thermostat t;
        public TempUpCommand(Thermostat t1) { t = t1; }
        public void Execute() { t.Increase(); }
        public void Undo() { t.Decrease(); }
    }

    class RemoteControl
    {
        Stack<ICommand> history = new Stack<ICommand>();

        public void Press(ICommand command)
        {
            command.Execute();
            history.Push(command);
        }

        public void Undo()
        {
            if (history.Count > 0)
                history.Pop().Undo();
            else
                Console.WriteLine("нет команд для отмены");
        }
    }

    static void TemplateDemo()
    {
        Beverage tea = new Tea();
        tea.Prepare();

        Console.WriteLine();

        Beverage coffee = new Coffee();
        coffee.Prepare();
    }

    abstract class Beverage
    {
        public void Prepare()
        {
            BoilWater();
            Brew();
            PourCup();
            AddCondiments();
        }

        void BoilWater()
        {
            Console.WriteLine("кипятим воду");
        }

        void PourCup()
        {
            Console.WriteLine("наливаем в чашку");
        }

        protected abstract void Brew();
        protected abstract void AddCondiments();
    }

    class Tea : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("завариваем чай");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("добавляем лимон");
        }
    }

    class Coffee : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("завариваем кофе");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("добавляем молоко и сахар");
        }
    }

    static void MediatorDemo()
    {
        ChatRoom chat = new ChatRoom();

        User u1 = new User("Алия", chat);
        User u2 = new User("Нургуль", chat);
        User u3 = new User("Руслан", chat);

        chat.AddUser(u1);
        chat.AddUser(u2);
        chat.AddUser(u3);

        u1.Send("привет всем!");
    }

    interface IMediator
    {
        void Send(string message, User sender);
        void AddUser(User user);
    }

    class ChatRoom : IMediator
    {
        List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void Send(string message, User sender)
        {
            foreach (User user in users)
            {
                if (user != sender)
                    user.Receive(message);
            }
        }
    }

    class User
    {
        string name;
        IMediator chat;

        public User(string name, IMediator chatRoom)
        {
            this.name = name;
            chat = chatRoom;
        }

        public void Send(string message)
        {
            Console.WriteLine(name + " отправил: " + message);
            chat.Send(message, this);
        }

        public void Receive(string message)
        {
            Console.WriteLine(name + " получил: " + message);
        }
    }
}