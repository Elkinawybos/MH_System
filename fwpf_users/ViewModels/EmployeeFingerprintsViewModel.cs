using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;


public class EmployeeFingerprintsViewModel
{
    private readonly DatabaseContext _db = new();

    public ObservableCollection<HR_EMP> Employees { get; set; } = new();

    private HR_EMP? _selectedEmployee;
    public HR_EMP? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            _selectedEmployee = value;
            _ = LoadFingerprintsAsync();
        }
    }

    public ObservableCollection<HR_FingerprintDevices> Devices { get; set; } = new();

    public HR_FingerprintDevices? SelectedDevice { get; set; }

    public ObservableCollection<HR_FingerprintUsers> Fingerprints { get; set; } = new();

    public EmployeeFingerprintsViewModel()
    {
        LoadEmployees();
        LoadDevices();
    }

    private void LoadEmployees()
    {
        Employees.Clear();
        foreach (var emp in _db.HR_EMP.AsNoTracking().OrderBy(x => x.FullName))
            Employees.Add(emp);
    }

    public void FilterEmployees(string text)
    {
        Employees.Clear();

        var query = _db.HR_EMP.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(text))
            query = query.Where(x => x.FullName.Contains(text) || x.EmpCode.Contains(text));

        foreach (var emp in query.OrderBy(x => x.FullName))
            Employees.Add(emp);
    }

    private void LoadDevices()
    {
        Devices.Clear();
        foreach (var d in _db.HR_FingerprintDevices.AsNoTracking())
            Devices.Add(d);
    }

    private async Task LoadFingerprintsAsync()
    {
        Fingerprints.Clear();

        if (SelectedEmployee == null)
            return;

        var list = await _db.HR_FingerprintUsers
            .Where(x => x.EmpID == SelectedEmployee.EmpID)
            .AsNoTracking()
            .ToListAsync();

        foreach (var f in list)
            Fingerprints.Add(f);
    }

    public async Task AddFingerprintAsync()
    {
        if (SelectedEmployee == null)
            return;

        var template = "FAKE_TEMPLATE_DATA";

        var fp = new HR_FingerprintUsers
        {
            EmpID = SelectedEmployee.EmpID,
            FingerID = new Random().Next(1, 10),
            TemplateData = System.Text.Encoding.UTF8.GetBytes(template),
            CreatedAt = DateTime.Now,
            IsActive = true
        };

        _db.HR_FingerprintUsers.Add(fp);
        await _db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }

    public async Task DeleteFingerprintAsync()
    {
        if (SelectedEmployee == null || Fingerprints.Count == 0)
            return;

        var fp = Fingerprints.First();

        _db.HR_FingerprintUsers.Remove(fp);
        await _db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }

    public async Task ReplaceFingerprintAsync()
    {
        if (SelectedEmployee == null || Fingerprints.Count == 0)
            return;

        var fp = Fingerprints.First();

        fp.TemplateData = System.Text.Encoding.UTF8.GetBytes("NEW_FAKE_TEMPLATE");
        fp.UpdatedAt = DateTime.Now;

        _db.HR_FingerprintUsers.Update(fp);
        await _db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }
}
