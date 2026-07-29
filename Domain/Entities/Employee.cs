using System;
using System.Collections.Generic;
using System.Text;
using Domain.Common;

namespace Domain.Entities;

public class Employee : AuditableEntity
{
    public string Name { get; private set; }

    public string Position { get; private set; }

    public string Phone { get; private set; }

    public bool Active { get; private set; }

    private Employee() { } // Necessário para o EF Core

    public Employee(string name, string position, string phone)
    {
        Name = name;
        Position = position;
        Phone = phone;
        Active = true;
    }

    public void Update(string name, string position, string phone)
    {
        Name = name;
        Position = position;
        Phone = phone;

        SetUpdated();
    }

    public void Activate()
    {
        Active = true;
        SetUpdated();
    }

    public void Deactivate()
    {
        Active = false;
        SetUpdated();
    }
}
