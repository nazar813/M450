namespace CalculatorApp;

public interface IDataService
{
    bool Open(string path);
    void Close();
    bool GetFirst(out int value); // gibt ersten Wert zurück
    bool GetNext(out int value);  // gibt nächsten Wert zurück, wenn Wert verfügbar ist
}
