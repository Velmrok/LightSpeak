using Microsoft.EntityFrameworkCore;
using ServersService.src.models;

namespace ServersService.src;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Server> Servers => Set<Server>();
    public DbSet<Channel> Channels => Set<Channel>();
    public DbSet<DmChannel> DmChannels => Set<DmChannel>();
    public DbSet<ServerChannel> ServerChannels => Set<ServerChannel>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<UserSnapshot> UserSnapshots => Set<UserSnapshot>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ChannelPermissionOverwrite> ChannelPermissionOverwrites => Set<ChannelPermissionOverwrite>();
    public DbSet<ServerBan> ServerBans => Set<ServerBan>();
    public DbSet<ServerInvite> ServerInvites => Set<ServerInvite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Server>()
            .HasMany(s => s.Channels)
            .WithOne(c => c.Server)
            .HasForeignKey(c => c.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Server>()
            .HasMany(s => s.Members)
            .WithOne(m => m.Server)
            .HasForeignKey(m => m.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Channel>()
            .HasMany(c => c.Messages)
            .WithOne(m => m.Channel)
            .HasForeignKey(m => m.ChannelId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ServerChannel>()
            .HasMany(c => c.PermissionOverwrites)
            .WithOne()
            .HasForeignKey(po => po.ChannelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Member>()
            .HasOne(m => m.Server)
            .WithMany(s => s.Members)
            .HasForeignKey(m => m.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Member>()
            .HasOne(m => m.User)
            .WithMany(u => u.Memberships)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Member>()
            .HasMany(m => m.Roles)
            .WithMany();
        

        modelBuilder.Entity<Member>()
            .HasKey(m => new { m.UserId, m.ServerId });

        modelBuilder.Entity<ChannelPermissionOverwrite>()
            .HasKey(cpo=> new { cpo.ChannelId, cpo.TargetId});
        modelBuilder.Entity<DmChannel>()
    .HasIndex(c => new { c.UserLowId, c.UserHighId }).IsUnique();
        modelBuilder.Entity<ChatMessage>()
            .HasIndex(m => m.SenderId);

        modelBuilder.Entity<ServerBan>()
            .HasKey(b => new { b.ServerId, b.UserId });
        modelBuilder.Entity<ServerBan>()
            .HasOne(b => b.Server)
            .WithMany()
            .HasForeignKey(b => b.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ServerInvite>()
            .HasKey(i => i.Code);
        modelBuilder.Entity<ServerInvite>()
            .HasOne(i => i.Server)
            .WithMany()
            .HasForeignKey(i => i.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

       
    }

}