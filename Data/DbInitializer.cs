using System;
using System.Collections.Generic;
using System.Linq;
using PlacementAI.API.Models;

namespace PlacementAI.API.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext db)
        {
            // Seed Study Materials if empty
            if (!db.StudyMaterials.Any())
            {
                var materials = new List<StudyMaterial>
                {
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "Quantitative Aptitude Formulas Cheat Sheet",
                        Module = "Aptitude",
                        Category = "Formula Sheets",
                        FilePath = "/uploads/materials/Aptitude_Formulas_Cheat_Sheet.pdf",
                        FileName = "Aptitude_Formulas_Cheat_Sheet.pdf",
                        FileSize = 120450,
                        UploadedAt = DateTime.UtcNow.AddDays(-10)
                    },
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "TCS NQT Quant Previous Year Solved Paper (2024)",
                        Module = "Aptitude",
                        Category = "Previous Papers",
                        FilePath = "/uploads/materials/TCS_NQT_Quant_2024.pdf",
                        FileName = "TCS_NQT_Quant_2024.pdf",
                        FileSize = 890300,
                        UploadedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "Dynamic Programming Patterns & Cheat Sheet",
                        Module = "Coding",
                        Category = "Formula Sheets",
                        FilePath = "/uploads/materials/DP_Patterns_Cheat_Sheet.pdf",
                        FileName = "DP_Patterns_Cheat_Sheet.pdf",
                        FileSize = 345000,
                        UploadedAt = DateTime.UtcNow.AddDays(-8)
                    },
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "Google OA LeetCode Medium Solved Solutions",
                        Module = "Coding",
                        Category = "Company Prep",
                        FilePath = "/uploads/materials/Google_OA_Solved_2025.pdf",
                        FileName = "Google_OA_Solved_2025.pdf",
                        FileSize = 1450200,
                        UploadedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "SQL Indexing & Query Tuning Guide",
                        Module = "Technical",
                        Category = "Formula Sheets",
                        FilePath = "/uploads/materials/SQL_Indexing_Guide.pdf",
                        FileName = "SQL_Indexing_Guide.pdf",
                        FileSize = 450120,
                        UploadedAt = DateTime.UtcNow.AddDays(-6)
                    },
                    new StudyMaterial
                    {
                        Id = Guid.NewGuid(),
                        Title = "Operating Systems & Memory Management Notes",
                        Module = "Technical",
                        Category = "Formula Sheets",
                        FilePath = "/uploads/materials/OS_Memory_Management.pdf",
                        FileName = "OS_Memory_Management.pdf",
                        FileSize = 720300,
                        UploadedAt = DateTime.UtcNow.AddDays(-1)
                    }
                };

                db.StudyMaterials.AddRange(materials);
                db.SaveChanges();
            }

            // Seed Video Playlists if empty
            if (!db.VideoPlaylists.Any())
            {
                var playlists = new List<VideoPlaylist>
                {
                    // Tamil
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "python-tamil",
                        Title = "Python Complete Course in Tamil | Logic First Tamil",
                        EmbedUrl = "https://www.youtube.com/embed/BiDOehqG68g?start=25520",
                        Desc = "Complete Python Beginner Course in Tamil with basics, OOP, Library Management Project, Advanced Topics, Pong game with Pygame, and Breakout Game.",
                        Chapters = "66 Chapters",
                        Tags = "Python;Pygame;Active Prep",
                        Language = "Tamil",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "sql-tamil",
                        Title = "SQL Complete Course | Database Systems Prep (Tamil)",
                        EmbedUrl = "https://www.youtube.com/embed/r5IyLq2k2Ps?start=9859",
                        Desc = "Comprehensive SQL database tutorial in Tamil. Learn database design, queries, table joins, index execution, and normalization keys.",
                        Chapters = "42 Chapters",
                        Tags = "SQL;Databases;DBMS",
                        Language = "Tamil",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "java-tamil",
                        Title = "Java Complete Course | Object Oriented Programming (Tamil)",
                        EmbedUrl = "https://www.youtube.com/embed/qOWPCPCDRZs",
                        Desc = "Learn Java backend development. Covers core OOP classes, inheritance, interfaces, multi-threading, and exception handlers.",
                        Chapters = "58 Chapters",
                        Tags = "Java;OOP;Classes",
                        Language = "Tamil",
                        Module = "Technical"
                    },
                    // Telugu
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "oops-telugu",
                        Title = "Java OOP Complete Course (Telugu Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/XBESTWKipko?list=PLz8gl4BEGkEERMPKxEojBKCJaFlU6y1i5",
                        Desc = "Object-Oriented Programming (OOP) concepts in Java covered step-by-step in Telugu: classes, encapsulation, inheritance, polymorphism, and abstraction.",
                        Chapters = "Playlist",
                        Tags = "Java;OOP;OOPs;Telugu",
                        Language = "Telugu",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "sql-telugu",
                        Title = "SQL Complete Course (Telugu Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/IiaRNmyxDAk?list=PLMsoMlKiKdU2bsNa141yxL77ce3Q22WyD",
                        Desc = "Database Management Systems and SQL tutorial series in Telugu covering normalization, queries, table joins, and constraints.",
                        Chapters = "Playlist",
                        Tags = "SQL;Databases;Telugu",
                        Language = "Telugu",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "java-telugu",
                        Title = "Java Programming Full Course (Telugu Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/_3GP0qyTbsI?list=PLz8gl4BEGkEGYXNZrIRHJUSoxS_FPBrDy",
                        Desc = "Learn Java language basics, core logic, variables, methods, packages, and Exception handling in Telugu.",
                        Chapters = "Playlist",
                        Tags = "Java;Coding;Telugu",
                        Language = "Telugu",
                        Module = "Technical"
                    },
                    // English
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "dbms-english",
                        Title = "SQL Database Complete Course (English)",
                        EmbedUrl = "https://www.youtube.com/embed/FR4QIeZaPeM",
                        Desc = "Complete SQL Database administration and query course by Programming with Mosh. Covers schemas, tables, relationships, joins, and aggregates.",
                        Chapters = "55 Chapters",
                        Tags = "SQL;Databases;DBMS",
                        Language = "English",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "python-english",
                        Title = "Python for Beginners Full Course (English)",
                        EmbedUrl = "https://www.youtube.com/embed/_uQrJ0TkZlc",
                        Desc = "Learn Python syntax, functions, loops, dictionaries, classes, and file handling in this English masterclass by Programming with Mosh.",
                        Chapters = "40 Chapters",
                        Tags = "Python;Syntax;Variables",
                        Language = "English",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "java-english",
                        Title = "Java Programming Masterclass (English)",
                        EmbedUrl = "https://www.youtube.com/embed/e5qpac0g49E",
                        Desc = "Comprehensive Java Course covering object-oriented concepts, exception handling, data structures, and thread control parameters in English.",
                        Chapters = "50 Chapters",
                        Tags = "Java;OOP;English",
                        Language = "English",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "oops-english",
                        Title = "OOP Object Oriented Programming Principles (English)",
                        EmbedUrl = "https://www.youtube.com/embed/pTB0EiLXUC8",
                        Desc = "Learn OOP core design paradigms: inheritance, encapsulation, polymorphism, and abstraction with clear examples in English.",
                        Chapters = "15 Chapters",
                        Tags = "OOP;Design Patterns;Concepts",
                        Language = "English",
                        Module = "Technical"
                    },
                    // Malayalam
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "java-malayalam",
                        Title = "Java Programming Masterclass (Malayalam Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/X7ARinxtS6g?list=PLpBZ1WWReseFhQkEQiqsDvsIBLP5Eo_5o",
                        Desc = "Step-by-step Java programming course in Malayalam covering object-oriented concepts, loops, methods, constructors, interfaces, and collections.",
                        Chapters = "Playlist",
                        Tags = "Java;OOP;Malayalam",
                        Language = "Malayalam",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "python-malayalam",
                        Title = "Python Programming Full Course (Malayalam Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/uEfKU8GMpeo?list=PLP1t_rSdq4Ckln7UmM4FTRvmne_NCVJA6",
                        Desc = "Complete Python script programming, variables, data structures, loops, functions, and library management projects in Malayalam.",
                        Chapters = "Playlist",
                        Tags = "Python;Variables;Malayalam",
                        Language = "Malayalam",
                        Module = "Technical"
                    },
                    new VideoPlaylist
                    {
                        Id = Guid.NewGuid(),
                        VideoId = "sql-malayalam",
                        Title = "SQL Database Complete Course (Malayalam Playlist)",
                        EmbedUrl = "https://www.youtube.com/embed/t7nCvgY0kxs?list=PL1JrLEBAapUXMuDKwPVVzhlBge9fdxV51",
                        Desc = "Learn relational database design, query triggers, joins, keys, and SQL procedures in Malayalam.",
                        Chapters = "Playlist",
                        Tags = "SQL;Databases;Malayalam",
                        Language = "Malayalam",
                        Module = "Technical"
                    }
                };

                db.VideoPlaylists.AddRange(playlists);
                db.SaveChanges();
            }
        }
    }
}
