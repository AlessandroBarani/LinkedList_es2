var head = new LinkedListItem<int>() { Value = 1 };
var current = head;

for (int i = 1; i < 20; i++)
{
    current.Next = new LinkedListItem<int>() { Value = i + 1 };
    current = current.Next;
}

current = head;
while (current != null)
{
    Console.WriteLine(current.Value);
    current = current.Next;
}
int posizioneNodo;
Console.WriteLine("Inserisci a che posizione inserire l'elemento: ");
while (!int.TryParse(Console.ReadLine(), out posizioneNodo))
{
    Console.WriteLine("ERRORE: DEVI INSERIRE UN NUMERO!");
}
Console.WriteLine();
current = head;


var nuovoNodo = new LinkedListItem<int>() { Value = 64 };
if (posizioneNodo >= 21)
{
    while (current.Value != 20)
    {
        current = current.Next;
    }
    current.Next = nuovoNodo;
    nuovoNodo.Next = null;
}
else 
{
    while (current.Value != posizioneNodo)
    {
        current = current.Next;
    }
    LinkedListItem<int> tempNodo = current.Next;
    current.Next = nuovoNodo;
    nuovoNodo.Next = tempNodo;
}

current = head;
while (current != null)
{
    Console.WriteLine(current.Value);
    current = current.Next;
}

class LinkedListItem<T>
{
    public T Value { get; set; }
    public LinkedListItem<T> Next { get; set; }
}