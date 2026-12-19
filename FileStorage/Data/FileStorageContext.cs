using System;
using System.Collections.Generic;
using FileStorage.Models;
using Microsoft.EntityFrameworkCore;

namespace FileStorage.Data;

public partial class FileStorageContext : DbContext
{
    public FileStorageContext(DbContextOptions<FileStorageContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Folder> Folders { get; set; }

    public virtual DbSet<Foldersfile> Foldersfiles { get; set; }

    public virtual DbSet<Foldersfolder> Foldersfolders { get; set; }

    public virtual DbSet<Promocode> Promocodes { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<Storage> Storages { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<Usersfile> Usersfiles { get; set; }

    public virtual DbSet<Usersubscription> Usersubscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("'-infinity'::date");
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Folder>(entity =>
        {
            entity.HasKey(e => e.FolderId).HasName("folders_pkey");

            entity.ToTable("folders");

            entity.Property(e => e.FolderId).HasColumnName("folder_id");
            entity.Property(e => e.DateOfLastUsage).HasColumnName("date_of_last_usage");
            entity.Property(e => e.DateOfLoading).HasColumnName("date_of_loading");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.StorageId).HasColumnName("storage_id");
            entity.Property(e => e.Weight).HasColumnName("weight");

            entity.HasOne(d => d.Storage).WithMany(p => p.Folders)
                .HasForeignKey(d => d.StorageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("folders_storage_id_fkey");
        });

        modelBuilder.Entity<Foldersfile>(entity =>
        {
            entity.HasKey(e => e.FolderFileId).HasName("foldersfiles_pkey");

            entity.ToTable("foldersfiles");

            entity.HasIndex(e => new { e.FolderId, e.FileId }, "foldersfiles_folder_id_file_id_key").IsUnique();

            entity.Property(e => e.FolderFileId).HasColumnName("folder_file_id");
            entity.Property(e => e.DateOfLastUsage).HasColumnName("date_of_last_usage");
            entity.Property(e => e.DateOfLoading).HasColumnName("date_of_loading");
            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.Filename).HasColumnName("filename");
            entity.Property(e => e.FolderId).HasColumnName("folder_id");

            entity.HasOne(d => d.File).WithMany(p => p.Foldersfiles)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("foldersfiles_file_id_fkey");

            entity.HasOne(d => d.Folder).WithMany(p => p.Foldersfiles)
                .HasForeignKey(d => d.FolderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("foldersfiles_folder_id_fkey");
        });

        modelBuilder.Entity<Foldersfolder>(entity =>
        {
            entity.HasKey(e => new { e.ExternalFolderId, e.InteriorFolderId }).HasName("foldersfolders_pkey");

            entity.ToTable("foldersfolders");

            entity.Property(e => e.ExternalFolderId).HasColumnName("external_folder_id");
            entity.Property(e => e.InteriorFolderId).HasColumnName("interior_folder_id");
        });

        modelBuilder.Entity<Promocode>(entity =>
        {
            entity.HasKey(e => e.PromocodeId).HasName("promocode_pkey");

            entity.ToTable("promocode");

            entity.HasIndex(e => e.Promocode1, "promocode_promocode_key").IsUnique();

            entity.Property(e => e.PromocodeId).HasColumnName("promocode_id");
            entity.Property(e => e.Discount)
                .HasPrecision(5, 2)
                .HasColumnName("discount");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Promocode1).HasColumnName("promocode");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Usages).HasColumnName("usages");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.PurchaseId).HasName("purchases_pkey");

            entity.ToTable("purchases");

            entity.Property(e => e.PurchaseId).HasColumnName("purchase_id");
            entity.Property(e => e.PromocodeId).HasColumnName("promocode_id");
            entity.Property(e => e.Purchase1)
                .HasColumnType("money")
                .HasColumnName("purchase");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Promocode).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.PromocodeId)
                .HasConstraintName("purchases_promocode_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchases_user_id_fkey");
        });

        modelBuilder.Entity<Storage>(entity =>
        {
            entity.HasKey(e => e.StorageId).HasName("storage_pkey");

            entity.ToTable("storage");

            entity.HasIndex(e => e.UserId, "storage_user_id_key").IsUnique();

            entity.Property(e => e.StorageId).HasColumnName("storage_id");
            entity.Property(e => e.UsedCapacity).HasColumnName("used_capacity");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.Storage)
                .HasForeignKey<Storage>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("storage_user_id_fkey");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("subscription_pkey");

            entity.ToTable("subscription");

            entity.HasIndex(e => e.Subscription1, "subscription_subscription_key").IsUnique();

            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
            entity.Property(e => e.Subscription1).HasColumnName("subscription");
            entity.Property(e => e.SubscriptionPricePerMonth)
                .HasColumnType("money")
                .HasColumnName("subscription_price_per_month");
            entity.Property(e => e.SubscriptionStorageLimit).HasColumnName("subscription_storage_limit");
        });

        modelBuilder.Entity<Usersfile>(entity =>
        {
            entity.HasKey(e => e.FileId).HasName("usersfiles_pkey");

            entity.ToTable("usersfiles");

            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.DateOfLastUsage).HasColumnName("date_of_last_usage");
            entity.Property(e => e.DateOfLoading).HasColumnName("date_of_loading");
            entity.Property(e => e.Encrypted).HasColumnName("encrypted");
            entity.Property(e => e.Extension).HasColumnName("extension");
            entity.Property(e => e.NeedEncryption).HasColumnName("need_encryption");
            entity.Property(e => e.Path).HasColumnName("path");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.Weight).HasColumnName("weight");
        });

        modelBuilder.Entity<Usersubscription>(entity =>
        {
            entity.HasKey(e => e.UserSubscriptionId).HasName("usersubscription_pkey");

            entity.ToTable("usersubscription");

            entity.HasIndex(e => e.PurchaseId, "usersubscription_purchase_id_key").IsUnique();

            entity.Property(e => e.UserSubscriptionId).HasColumnName("user_subscription_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PurchaseId).HasColumnName("purchase_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Purchase).WithOne(p => p.Usersubscription)
                .HasForeignKey<Usersubscription>(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usersubscription_purchase_id_fkey");

            entity.HasOne(d => d.Subscription).WithMany(p => p.Usersubscriptions)
                .HasForeignKey(d => d.SubscriptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usersubscription_subscription_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Usersubscriptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usersubscription_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
