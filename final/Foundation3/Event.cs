using System;

public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string title, string description, string date,
        string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    // Returns the standard information for an event.
    public string GetStandardDetails()
    {
        return $"Title: {_title}\n" +
               $"Description: {_description}\n" +
               $"Date: {_date}\n" +
               $"Time: {_time}\n" +
               $"Address:\n{_address.GetFullAddress()}";
    }

    // Returns the full details of an event.
    public virtual string GetFullDetails()
    {
        return GetStandardDetails() + $"\nEvent type: {GetEventType()}";
    }

    // Returns a short description of an event.
    public string GetShortDescription()
    {
        return $"Event type: {GetEventType()}\n" +
               $"Title: {_title}\n" +
               $"Date: {_date}";
    }

    public virtual string GetEventType()
    {
        return "Event";
    }
}