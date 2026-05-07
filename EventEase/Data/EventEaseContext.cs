using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Data
{
    public class EventEaseContext : DbContext
    {
        public EventEaseContext (DbContextOptions<EventEaseContext> options)
            : base(options)
        {
        }

        public DbSet<EventEase.Models.Venue> Venue { get; set; } = default!;
        public DbSet<EventEase.Models.Event> Event { get; set; } = default!;
        public DbSet<EventEase.Models.Booking> Booking { get; set; } = default!;
       protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>()
           .HasOne(b => b.Event)
           .WithMany(e => e.Bookings)
           .HasForeignKey(b => b.Event_Id);

            modelBuilder.Entity<Booking>()
             .HasOne(b => b.Venue)
             .WithMany(v => v.Bookings)
             .HasForeignKey(b => b.Venue_Id);
        }
         
    }
}
