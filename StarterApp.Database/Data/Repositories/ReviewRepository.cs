using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Models;

namespace StarterApp.Database.Data.Repositories;

public class ReviewRepository : IRepository<Review>
{
    private readonly AppDbContext _db;

    // gets the database
    public ReviewRepository(AppDbContext db)
    {
        _db = db;
    }

    // gets all reviews
    public async Task<List<Review>> GetAllAsync()
    {
        return await _db.Reviews
            .Include(review => review.Rental)
            .Include(review => review.Reviewer)
            .ToListAsync();
    }

    // gets one review
    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _db.Reviews
            .Include(review => review.Rental)
            .Include(review => review.Reviewer)
            .FirstOrDefaultAsync(review => review.Id == id);
    }

    // saves a review
    public async Task AddAsync(Review review)
    {
        _db.Reviews.Add(review);

        await _db.SaveChangesAsync();
    }

    // updates a review
    public async Task UpdateAsync(Review review)
    {
        _db.Reviews.Update(review);

        await _db.SaveChangesAsync();
    }

    // deletes a review
    public async Task DeleteAsync(int id)
    {
        var review = await _db.Reviews.FindAsync(id);

        if (review != null)
        {
            _db.Reviews.Remove(review);

            await _db.SaveChangesAsync();
        }
    }
}