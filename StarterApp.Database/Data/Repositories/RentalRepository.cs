using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Models;

namespace StarterApp.Database.Data.Repositories;

public class RentalRepository : IRepository<Rental>
{
    private readonly AppDbContext _db;

    // gets the database
    public RentalRepository(AppDbContext db)
    {
        _db = db;
    }

    // gets all rentals
    public async Task<List<Rental>> GetAllAsync()
    {
        return await _db.Rentals
            .Include(rental => rental.Item)
            .Include(rental => rental.Owner)
            .Include(rental => rental.Borrower)
            .ToListAsync();
    }

    // gets one rental
    public async Task<Rental?> GetByIdAsync(int id)
    {
        return await _db.Rentals
            .Include(rental => rental.Item)
            .Include(rental => rental.Owner)
            .Include(rental => rental.Borrower)
            .FirstOrDefaultAsync(rental => rental.Id == id);
    }

    // saves a rental
    public async Task AddAsync(Rental rental)
    {
        _db.Rentals.Add(rental);

        await _db.SaveChangesAsync();
    }

    // updates a rental
    public async Task UpdateAsync(Rental rental)
    {
        _db.Rentals.Update(rental);

        await _db.SaveChangesAsync();
    }

    // deletes a rental
    public async Task DeleteAsync(int id)
    {
        var rental = await _db.Rentals.FindAsync(id);

        if (rental != null)
        {
            _db.Rentals.Remove(rental);

            await _db.SaveChangesAsync();
        }
    }
}
