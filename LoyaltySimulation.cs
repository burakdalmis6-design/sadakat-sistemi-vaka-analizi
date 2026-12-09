using System;
using System.Collections.Generic;

namespace LoyaltyCaseStudy
{
    public class LoyaltySystem
    {
        private int _points = 0;
        private int _actionCount = 0;
        private readonly int _maxQuota;
        private readonly HashSet<string> _activePackages = new HashSet<string>();
        private readonly HashSet<string> _processedKeys = new HashSet<string>();

        public LoyaltySystem(int maxQuota = 36)
        {
            _maxQuota = maxQuota;
        }

        // Hatalı akış: Paket zaten tanımlı mı diye bakmadan sadece genel kotayı sayıyor
        public string ClaimPackageVulnerable(string userId, string packageId)
        {
            if (_actionCount >= _maxQuota)
            {
                return $"Kota doldu ({_maxQuota}/{_maxQuota}).";
            }

            _activePackages.Add(packageId);
            _actionCount++;
            _points += 100;

            return $"6 GB aktif | Kota: {_actionCount}/{_maxQuota} | Puan: {_points}";
        }

        // Düzeltilmiş akış: Aynı dönemdeki tekrar istekleri anahtar üzerinden engelliyor
        public string ClaimPackageSecure(string userId, string packageId, string period)
        {
            string key = $"{userId}:{packageId}:{period}";

            if (_processedKeys.Contains(key))
            {
                return $"Tekrar istek engellendi ({key}) | Puan: {_points}";
            }

            _processedKeys.Add(key);
            _activePackages.Add(packageId);
            _points += 100;

            return $"6 GB aktif ({key}) | Puan: {_points}";
        }
    }

    internal class Program
    {
        private static void Main()
        {
            Console.WriteLine("--- Hatalı Akış ---");
            var buggy = new LoyaltySystem();
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{i}. deneme -> {buggy.ClaimPackageVulnerable("user_1042", "edu_6gb")}");
            }

            Console.WriteLine("\n--- Idempotency Eklenmiş Akış ---");
            var fixedSystem = new LoyaltySystem();
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{i}. deneme -> {fixedSystem.ClaimPackageSecure("user_1042", "edu_6gb", "2026-12")}");
            }
        }
    }
}