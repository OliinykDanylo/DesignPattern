namespace DesignPattern.Observer
{
    public class ConcreteObserver(string userName) : IObserver
    {
        public string UserName { get; } = userName;
        
        private ISubject? _subject;
        
        public void AddSubscriber(ISubject subject)
        {
            _subject = subject;
            subject.RegisterObserver(this);
        }
        
        public void RemoveSubscriber(ISubject subject)
        {
            subject.RemoveObserver(this);

            if (_subject == subject)
            {
                _subject = null;
            }
        }
        
        public void Update(string availability)
        {
            Console.WriteLine($"Hello {UserName}, the product is now '{availability}'.");
        }
    }
}