using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;

namespace PlacementAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeTemplatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResumeTemplatesController(AppDbContext context)
        {
            _context = context;
        }

        private static readonly List<ResumeTemplate> _seedTemplates = new List<ResumeTemplate>
        {
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                Name = "Modern Minimalist",
                Category = "Engineering",
                Description = "Sleek single-column layout ideal for SDE, backend, and data engineering roles. Heavy metric density with minimal decoration.",
                HeaderLayout = "center",
                Sections = "summary,experience,education,skills,projects,certifications",
                ThemeJson = "{\"primaryColor\":\"#0F172A\",\"accentColor\":\"#2563EB\",\"font\":\"Inter\",\"accentStyle\":\"underline\",\"sectionSpacing\":\"normal\",\"bulletStyle\":\"dash\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#0F172A",
                Tags = "ATS Friendly,Popular",
                HtmlLayout = "<div class='modern-minimalist'><div class='header'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><h2 contenteditable='true' data-field='role'>{{Role}}</h2><div class='contact'><span contenteditable='true' data-field='email'>{{Email}}</span> &bull; <span contenteditable='true' data-field='phone'>{{Phone}}</span> &bull; <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section'><div class='section-title'>Professional Summary</div><p contenteditable='true' data-field='summary' class='summary-text'>{{Summary}}</p></div><div class='section'><div class='section-title'>Education</div><div class='row'><div class='left'><strong contenteditable='true' data-field='degree'>{{Degree}}</strong><br/><span contenteditable='true' data-field='school'>{{School}}</span></div><div class='right'><span contenteditable='true' data-field='duration'>{{Duration}}</span><br/>CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div><div class='section'><div class='section-title'>Technical Skills</div><div class='skills-grid'><div><strong>Languages:</strong> <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div><strong>Frameworks:</strong> <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span></div><div><strong>Tools:</strong> <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='section'><div class='section-title'>Projects</div><div class='project-header'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong> &bull; <span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-text'>{{ProjectText}}</p></div><div class='section'><div class='section-title'>Certifications</div><p contenteditable='true' data-field='certifications' class='cert-text'>{{Certifications}}</p></div></div>",
                CssLayout = ".modern-minimalist { font-family: 'Inter', sans-serif; color: #1e293b; line-height: 1.4; padding: 15px; } .modern-minimalist .header { text-align: center; margin-bottom: 15px; border-bottom: 2px solid #0f172a; padding-bottom: 8px; } .modern-minimalist h1 { font-size: 24px; font-weight: 800; color: #0f172a; margin: 0; } .modern-minimalist h2 { font-size: 12px; font-weight: 600; color: #2563eb; text-transform: uppercase; margin-top: 2px; } .modern-minimalist .contact { font-size: 10px; color: #64748b; margin-top: 4px; font-family: monospace; } .modern-minimalist .section { margin-top: 12px; } .modern-minimalist .section-title { font-size: 11px; font-weight: 700; text-transform: uppercase; color: #0f172a; border-bottom: 1px solid #e2e8f0; padding-bottom: 2px; margin-bottom: 4px; letter-spacing: 0.5px; } .modern-minimalist .summary-text, .modern-minimalist .bullet-text, .modern-minimalist .cert-text { font-size: 11.5px; color: #334155; text-align: justify; margin: 0; white-space: pre-wrap; } .modern-minimalist .row { display: flex; justify-content: space-between; font-size: 11.5px; margin-top: 2px; } .modern-minimalist .skills-grid { font-size: 11.5px; display: flex; flex-direction: column; gap: 2px; } .modern-minimalist .project-header { display: flex; justify-content: space-between; font-size: 11.5px; font-weight: 700; margin-bottom: 2px; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000002"),
                Name = "Executive Corporate",
                Category = "Finance & Consulting",
                Description = "Traditional prestige serif layout featuring clean underlines, centered header, and structured interests columns.",
                HeaderLayout = "left",
                Sections = "summary,education,experience,skills,projects,certifications",
                ThemeJson = "{\"primaryColor\":\"#1e293b\",\"accentColor\":\"#2d3748\",\"font\":\"Georgia\",\"accentStyle\":\"border-bottom\",\"sectionSpacing\":\"loose\",\"bulletStyle\":\"bullet\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#1e293b",
                Tags = "Consulting,Finance",
                HtmlLayout = "<div class='executive-corporate-premium'><div class='header'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><div class='subtitle' contenteditable='true' data-field='role'>{{Role}}</div><div class='contact-row'><span contenteditable='true' data-field='phone'>{{Phone}}</span> &bull; <span contenteditable='true' data-field='email'>{{Email}}</span> &bull; <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section'><h3 class='section-title'>Summary</h3><p class='section-text' contenteditable='true' data-field='summary'>{{Summary}}</p></div><div class='section'><h3 class='section-title'>Skills</h3><div class='skills-group'><div><strong>Languages:</strong> <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div><strong>Frameworks & Tools:</strong> <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span>, <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='section'><h3 class='section-title'>Experience</h3><div class='experience-item'><div class='row-header'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong><span class='date' contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p class='bullet-text' contenteditable='true' data-field='projectText'>{{ProjectText}}</p></div></div><div class='section'><h3 class='section-title'>Education</h3><div class='education-item'><div class='row-header'><strong contenteditable='true' data-field='school'>{{School}}</strong><span class='date' contenteditable='true' data-field='duration'>{{Duration}}</span></div><div class='edu-detail'><span contenteditable='true' data-field='degree'>{{Degree}}</span> (CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span>)</div></div></div><div class='section'><h3 class='section-title'>Courses & Certificates</h3><p class='bullet-text' contenteditable='true' data-field='certifications'>{{Certifications}}</p></div></div>",
                CssLayout = ".executive-corporate-premium { font-family: 'Georgia', serif; color: #1a202c; padding: 25px; line-height: 1.5; } .executive-corporate-premium .header { text-align: center; margin-bottom: 20px; } .executive-corporate-premium h1 { font-size: 26px; font-weight: 700; text-transform: uppercase; letter-spacing: 1px; color: #000000; margin: 0; } .executive-corporate-premium .subtitle { font-size: 13px; color: #4a5568; text-transform: uppercase; margin-top: 4px; letter-spacing: 0.5px; } .executive-corporate-premium .contact-row { font-size: 11px; color: #718096; margin-top: 6px; } .executive-corporate-premium .section { margin-top: 18px; } .executive-corporate-premium .section-title { font-size: 12px; font-weight: 700; text-transform: uppercase; text-align: center; border-bottom: 1.5px solid #2d3748; padding-bottom: 3px; margin: 0 0 10px 0; color: #2d3748; letter-spacing: 1px; } .executive-corporate-premium .section-text, .executive-corporate-premium .bullet-text { font-size: 11.5px; color: #2d3748; text-align: justify; margin: 0; white-space: pre-wrap; } .executive-corporate-premium .skills-group { font-size: 11.5px; display: flex; flex-direction: column; gap: 4px; } .executive-corporate-premium .row-header { display: flex; justify-content: space-between; font-size: 12px; font-weight: 700; color: #2d3748; } .executive-corporate-premium .date { font-weight: normal; font-size: 11px; color: #4a5568; } .executive-corporate-premium .edu-detail { font-size: 11.5px; color: #4a5568; margin-top: 2px; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000003"),
                Name = "Creative Developer",
                Category = "Design & Frontend",
                Description = "Two-column layout with a deep blue left sidebar, circular profile photo placeholder, and clear right-column sections.",
                HeaderLayout = "sidebar",
                Sections = "skills,summary,projects,experience,education,certifications",
                ThemeJson = "{\"primaryColor\":\"#1b6392\",\"accentColor\":\"#1b6392\",\"font\":\"Inter\",\"accentStyle\":\"sidebar-premium\",\"sectionSpacing\":\"compact\",\"bulletStyle\":\"arrow\",\"sidebarBg\":\"#1b6392\"}",
                IsATSFriendly = false,
                HasSidebar = true,
                PreviewColor = "#1b6392",
                Tags = "Creative,Interviews",
                HtmlLayout = "<div class='creative-developer-premium'><div class='sidebar-blue'><div class='avatar-container'><img src='{{ProfilePhoto}}' class='avatar' alt='Profile Photo' /></div><h1 contenteditable='true' data-field='name' class='name-white'>{{Name}}</h1><h2 contenteditable='true' data-field='role' class='role-light'>{{Role}}</h2><div class='divider-sidebar'></div><div class='sidebar-group'><h3 class='sidebar-title'>Details</h3><div class='sidebar-item' contenteditable='true' data-field='phone'>{{Phone}}</div><div class='sidebar-item' contenteditable='true' data-field='email'>{{Email}}</div><div class='sidebar-item' contenteditable='true' data-field='linkedin'>{{Linkedin}}</div></div><div class='sidebar-group'><h3 class='sidebar-title'>Tools of the trade</h3><div class='sidebar-item-list' contenteditable='true' data-field='tools'>{{Tools}}</div></div><div class='sidebar-group'><h3 class='sidebar-title'>Languages</h3><div class='sidebar-item-list' contenteditable='true' data-field='languages'>{{Languages}}</div></div><div class='sidebar-group'><h3 class='sidebar-title'>Hobbies</h3><div class='sidebar-item-list' contenteditable='true' data-field='frameworks'>{{Frameworks}}</div></div></div><div class='main-right'><div class='section-right'><h3 class='title-right'><span class='icon-right'>👤</span> Profile</h3><p contenteditable='true' data-field='summary' class='summary-text'>{{Summary}}</p></div><div class='section-right'><h3 class='title-right'><span class='icon-right'>💻</span> Experience</h3><div class='experience-item'><div class='exp-title-row'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong></div><div class='exp-subtitle-row'><span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-text'>{{ProjectText}}</p></div></div><div class='section-right'><h3 class='title-right'><span class='icon-right'>🎓</span> Education</h3><div class='education-item'><div class='edu-title-row'><strong contenteditable='true' data-field='degree'>{{Degree}}</strong></div><div class='edu-subtitle-row'><span contenteditable='true' data-field='school'>{{School}}</span> &bull; <span contenteditable='true' data-field='duration'>{{Duration}}</span></div><div class='edu-gpa'>CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div><div class='section-right'><h3 class='title-right'><span class='icon-right'>🏆</span> Certificates</h3><p contenteditable='true' data-field='certifications' class='cert-text'>{{Certifications}}</p></div></div></div>",
                CssLayout = ".creative-developer-premium { display: flex; font-family: 'Inter', sans-serif; color: #334155; min-height: 297mm; } .creative-developer-premium .sidebar-blue { width: 35%; background: #1b6392; color: white; padding: 25px 15px; display: flex; flex-direction: column; gap: 18px; } .creative-developer-premium .avatar-container { text-align: center; } .creative-developer-premium .avatar { border-radius: 50%; width: 110px; height: 110px; border: 3px solid #ffffff; object-fit: cover; display: block; margin: 0 auto; } .creative-developer-premium .name-white { font-size: 22px; font-weight: 800; margin: 0; color: white; text-align: center; } .creative-developer-premium .role-light { font-size: 11px; font-weight: 500; color: #cce3f5; text-transform: uppercase; margin-top: 4px; text-align: center; } .creative-developer-premium .divider-sidebar { width: 50px; height: 1px; background: rgba(255,255,255,0.3); margin: 10px auto; } .creative-developer-premium .sidebar-group { display: flex; flex-direction: column; gap: 6px; } .creative-developer-premium .sidebar-title { font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.5px; color: white; margin: 0 0 4px 0; border-bottom: 1px solid rgba(255,255,255,0.15); padding-bottom: 3px; } .creative-developer-premium .sidebar-item, .creative-developer-premium .sidebar-item-list { font-size: 10.5px; color: #e2f1fc; line-height: 1.4; white-space: pre-wrap; word-break: break-word; } .creative-developer-premium .main-right { width: 65%; padding: 25px 20px; display: flex; flex-direction: column; gap: 15px; } .creative-developer-premium .section-right { display: flex; flex-direction: column; } .creative-developer-premium .title-right { font-size: 13px; font-weight: 700; text-transform: uppercase; color: #1b6392; display: flex; align-items: center; gap: 6px; border-bottom: 2px solid #e2e8f0; padding-bottom: 4px; margin: 0 0 8px 0; } .creative-developer-premium .summary-text, .creative-developer-premium .bullet-text, .creative-developer-premium .cert-text { font-size: 11px; text-align: justify; margin: 0; white-space: pre-wrap; line-height: 1.5; color: #475569; } .creative-developer-premium .experience-item, .creative-developer-premium .education-item { display: flex; flex-direction: column; gap: 3px; } .creative-developer-premium .exp-title-row, .creative-developer-premium .edu-title-row { display: flex; justify-content: space-between; font-size: 11.5px; font-weight: 700; color: #1e293b; } .creative-developer-premium .exp-subtitle-row, .creative-developer-premium .edu-subtitle-row { display: flex; justify-content: space-between; font-size: 10.5px; color: #64748b; margin-bottom: 2px; } .creative-developer-premium .edu-gpa { font-size: 10px; color: #10B981; font-weight: 700; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000004"),
                Name = "Academic Standard",
                Category = "Research & Academia",
                Description = "Strict academic CV format for PhD, research assistant, and graduate school applications with publication-ready structure.",
                HeaderLayout = "academic",
                Sections = "summary,education,experience,projects,skills,certifications",
                ThemeJson = "{\"primaryColor\":\"#065F46\",\"accentColor\":\"#059669\",\"font\":\"Georgia\",\"accentStyle\":\"thick-border\",\"sectionSpacing\":\"loose\",\"bulletStyle\":\"bullet\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#065F46",
                Tags = "BITS Standard,Academic",
                HtmlLayout = "<div class='academic-standard'><div class='header'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><h2 contenteditable='true' data-field='role'>{{Role}}</h2><div class='contact'><span contenteditable='true' data-field='email'>{{Email}}</span> | <span contenteditable='true' data-field='phone'>{{Phone}}</span> | <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section'><div class='section-title'>Research Objective</div><p contenteditable='true' data-field='summary' class='summary-text'>{{Summary}}</p></div><div class='section'><div class='section-title'>Education & Academic Credentials</div><div class='row'><div class='left'><strong contenteditable='true' data-field='degree'>{{Degree}}</strong><br/><span contenteditable='true' data-field='school'>{{School}}</span></div><div class='right'><span contenteditable='true' data-field='duration'>{{Duration}}</span><br/>Cumulative CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div><div class='section'><div class='section-title'>Technical Proficiency</div><div class='skills-grid'><div><strong>Languages:</strong> <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div><strong>Frameworks:</strong> <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span></div><div><strong>Tools:</strong> <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='section'><div class='section-title'>Academic Research & Projects</div><div class='project-header'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong> &bull; <span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-text'>{{ProjectText}}</p></div><div class='section'><div class='section-title'>Selected Certifications & Achievements</div><p contenteditable='true' data-field='certifications' class='cert-text'>{{Certifications}}</p></div></div>",
                CssLayout = ".academic-standard { font-family: 'Georgia', serif; color: #1e293b; line-height: 1.5; padding: 25px; } .academic-standard .header { text-align: center; margin-bottom: 20px; } .academic-standard h1 { font-size: 26px; font-weight: 500; color: #065F46; margin: 0; } .academic-standard h2 { font-size: 13px; font-weight: 400; color: #64748b; text-transform: uppercase; margin-top: 4px; } .academic-standard .contact { font-size: 11px; color: #334155; margin-top: 6px; } .academic-standard .section { margin-top: 18px; } .academic-standard .section-title { font-size: 12px; font-weight: 700; text-transform: uppercase; color: #065F46; border-bottom: 2px solid #065F46; padding-bottom: 3px; margin-bottom: 8px; } .academic-standard .summary-text, .academic-standard .bullet-text, .academic-standard .cert-text { font-size: 11.5px; color: #334155; text-align: justify; margin: 0; white-space: pre-wrap; } .academic-standard .row { display: flex; justify-content: space-between; font-size: 11.5px; margin-top: 4px; } .academic-standard .skills-grid { font-size: 11.5px; display: flex; flex-direction: column; gap: 4px; } .academic-standard .project-header { display: flex; justify-content: space-between; font-size: 11.5px; font-weight: 700; margin-bottom: 4px; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000005"),
                Name = "Simple Tech CV",
                Category = "ATS Maximum",
                Description = "Stripped-back, zero-decoration single-column that maximizes keyword surface area for ATS web crawlers. Highest parse scores.",
                HeaderLayout = "minimal",
                Sections = "summary,skills,experience,projects,education,certifications",
                ThemeJson = "{\"primaryColor\":\"#0284C7\",\"accentColor\":\"#0284C7\",\"font\":\"Courier New\",\"accentStyle\":\"none\",\"sectionSpacing\":\"compact\",\"bulletStyle\":\"dash\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#0284C7",
                Tags = "ATS High Score,Minimal",
                HtmlLayout = "<div class='simple-tech'><div class='header'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><h2 contenteditable='true' data-field='role'>{{Role}}</h2><div class='contact'><span contenteditable='true' data-field='email'>{{Email}}</span> | <span contenteditable='true' data-field='phone'>{{Phone}}</span> | <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section'><div class='section-title'>SUMMARY</div><p contenteditable='true' data-field='summary' class='summary-text'>{{Summary}}</p></div><div class='section'><div class='section-title'>SKILLS</div><div class='skills-grid'><div>LANGUAGES: <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div>FRAMEWORKS: <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span></div><div>TOOLS: <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='section'><div class='section-title'>PROJECTS</div><div class='project-header'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong> &bull; <span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-text'>{{ProjectText}}</p></div><div class='section'><div class='section-title'>EDUCATION</div><div class='row'><div class='left'><strong contenteditable='true' data-field='degree'>{{Degree}}</strong> - <span contenteditable='true' data-field='school'>{{School}}</span></div><div class='right'><span contenteditable='true' data-field='duration'>{{Duration}}</span> | CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div><div class='section'><div class='section-title'>CERTIFICATIONS</div><p contenteditable='true' data-field='certifications' class='cert-text'>{{Certifications}}</p></div></div>",
                CssLayout = ".simple-tech { font-family: 'Courier New', monospace; color: #111827; line-height: 1.3; padding: 15px; } .simple-tech .header { border-bottom: 1px dashed #111827; padding-bottom: 6px; margin-bottom: 10px; } .simple-tech h1 { font-size: 22px; font-weight: 700; margin: 0; } .simple-tech h2 { font-size: 12px; font-weight: 600; margin-top: 2px; text-transform: uppercase; color: #0284C7; } .simple-tech .contact { font-size: 11px; margin-top: 4px; } .simple-tech .section { margin-top: 12px; } .simple-tech .section-title { font-size: 12px; font-weight: 700; border-bottom: 1px solid #111827; padding-bottom: 2px; margin-bottom: 4px; letter-spacing: 1px; } .simple-tech .summary-text, .simple-tech .bullet-text, .simple-tech .cert-text { font-size: 11px; margin: 0; white-space: pre-wrap; } .simple-tech .row { display: flex; justify-content: space-between; font-size: 11px; } .simple-tech .skills-grid { font-size: 11px; display: flex; flex-direction: column; gap: 2px; } .simple-tech .project-header { display: flex; justify-content: space-between; font-size: 11px; font-weight: 700; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000006"),
                Name = "Data Analyst Pro",
                Category = "Data & Analytics",
                Description = "Teal sidebar layout with progress/expertise metrics indicators, personal quote block, and quantitative summaries.",
                HeaderLayout = "data",
                Sections = "summary,skills,projects,experience,education,certifications",
                ThemeJson = "{\"primaryColor\":\"#005f73\",\"accentColor\":\"#0a9396\",\"font\":\"Inter\",\"accentStyle\":\"teal-metrics\",\"sectionSpacing\":\"normal\",\"bulletStyle\":\"metric\"}",
                IsATSFriendly = true,
                HasSidebar = true,
                PreviewColor = "#005f73",
                Tags = "Data Science,Analytics",
                HtmlLayout = "<div class='data-analyst-premium'><div class='teal-sidebar'><h1 contenteditable='true' data-field='name' class='name-white'>{{Name}}</h1><div class='divider-bar-teal'></div><div class='sidebar-group'><h3 class='sidebar-title'>Skills</h3><div class='sidebar-item' contenteditable='true' data-field='languages'>{{Languages}}</div></div><div class='sidebar-group'><h3 class='sidebar-title'>Industry Expertise</h3><div class='skills-progress'><div class='progress-label'>Data Analytics &bull; 90%</div><div class='progress-track'><div class='progress-fill' style='width: 90%'></div></div></div><div class='skills-progress'><div class='progress-label'>Machine Learning &bull; 80%</div><div class='progress-track'><div class='progress-fill' style='width: 80%'></div></div></div><div class='skills-progress'><div class='progress-label'>SQL & BI tools &bull; 85%</div><div class='progress-track'><div class='progress-fill' style='width: 85%'></div></div></div></div><div class='sidebar-group'><h3 class='sidebar-title'>Tools of the trade</h3><div class='sidebar-item-list' contenteditable='true' data-field='tools'>{{Tools}}</div></div><div class='sidebar-group'><h3 class='sidebar-title'>Favourite Quote</h3><p class='quote-text'>\"Data is the new oil. It is valuable, but if unrefined it cannot really be used.\"</p></div></div><div class='main-content-teal'><div class='header-teal'><h2 contenteditable='true' data-field='role' class='role-teal'>{{Role}}</h2><div class='contact-teal'><span contenteditable='true' data-field='phone'>{{Phone}}</span> &bull; <span contenteditable='true' data-field='email'>{{Email}}</span> &bull; <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section-teal'><h3 class='section-title-teal'>Summary</h3><p contenteditable='true' data-field='summary' class='summary-teal'>{{Summary}}</p></div><div class='section-teal'><h3 class='section-title-teal'>Experience</h3><div class='exp-item-teal'><div class='exp-title-row-teal'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong><span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-teal'>{{ProjectText}}</p></div></div><div class='section-teal'><h3 class='section-title-teal'>Education</h3><div class='edu-item-teal'><div class='edu-title-row-teal'><strong contenteditable='true' data-field='degree'>{{Degree}}</strong><span contenteditable='true' data-field='duration'>{{Duration}}</span></div><div contenteditable='true' data-field='school' class='school-teal'>{{School}}</div><div class='gpa-teal'>CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div><div class='section-teal'><h3 class='section-title-teal'>Certificates</h3><p contenteditable='true' data-field='certifications' class='cert-teal'>{{Certifications}}</p></div></div></div>",
                CssLayout = ".data-analyst-premium { display: flex; font-family: 'Inter', sans-serif; color: #2d3748; min-height: 297mm; } .data-analyst-premium .teal-sidebar { width: 35%; background: #005f73; color: white; padding: 25px 15px; display: flex; flex-direction: column; gap: 20px; } .data-analyst-premium .name-white { font-size: 24px; font-weight: 800; text-transform: uppercase; text-align: center; color: white; margin: 0; line-height: 1.1; } .data-analyst-premium .divider-bar-teal { width: 40px; height: 3px; background: #0a9396; margin: 10px auto; } .data-analyst-premium .sidebar-group { display: flex; flex-direction: column; gap: 6px; } .data-analyst-premium .sidebar-title { font-size: 11px; font-weight: 700; text-transform: uppercase; color: #e0f2f1; border-bottom: 1px solid rgba(255,255,255,0.2); padding-bottom: 4px; margin: 0 0 4px 0; } .data-analyst-premium .sidebar-item, .data-analyst-premium .sidebar-item-list { font-size: 10.5px; color: #e0f2f1; line-height: 1.4; white-space: pre-wrap; } .data-analyst-premium .skills-progress { display: flex; flex-direction: column; gap: 3px; margin-top: 6px; } .data-analyst-premium .progress-label { font-size: 10px; color: #e0f2f1; } .data-analyst-premium .progress-track { width: 100%; height: 4px; background: rgba(255,255,255,0.25); border-radius: 2px; } .data-analyst-premium .progress-fill { height: 100%; background: #0a9396; border-radius: 2px; } .data-analyst-premium .quote-text { font-size: 10px; font-style: italic; color: #e0f2f1; text-align: center; margin: 0; } .data-analyst-premium .main-content-teal { width: 65%; padding: 25px 20px; display: flex; flex-direction: column; gap: 15px; } .data-analyst-premium .header-teal { border-bottom: 1.5px solid #005f73; padding-bottom: 8px; } .data-analyst-premium .role-teal { font-size: 18px; font-weight: 700; color: #005f73; margin: 0; } .data-analyst-premium .contact-teal { font-size: 11px; color: #4a5568; margin-top: 4px; } .data-analyst-premium .section-title-teal { font-size: 12px; font-weight: 700; text-transform: uppercase; color: #005f73; border-bottom: 1.5px solid #e2e8f0; padding-bottom: 3px; margin: 0 0 6px 0; } .data-analyst-premium .summary-teal, .data-analyst-premium .bullet-teal, .data-analyst-premium .cert-teal { font-size: 11px; line-height: 1.5; color: #4a5568; text-align: justify; margin: 0; white-space: pre-wrap; } .data-analyst-premium .exp-title-row-teal, .data-analyst-premium .edu-title-row-teal { display: flex; justify-content: space-between; font-size: 11.5px; font-weight: 700; color: #2d3748; } .data-analyst-premium .school-teal { font-size: 11px; color: #4a5568; margin-top: 2px; } .data-analyst-premium .gpa-teal { font-size: 10px; color: #10b981; font-weight: 700; margin-top: 2px; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000007"),
                Name = "Google Style",
                Category = "FAANG",
                Description = "Clean white resume inspired by FAANG submission guidelines. No graphics, no borders, pure content density.",
                HeaderLayout = "google",
                Sections = "education,experience,projects,skills,certifications",
                ThemeJson = "{\"primaryColor\":\"#1F2937\",\"accentColor\":\"#4285F4\",\"font\":\"Arial\",\"accentStyle\":\"none\",\"sectionSpacing\":\"compact\",\"bulletStyle\":\"bullet\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#1F2937",
                Tags = "FAANG,Google,Amazon",
                HtmlLayout = "<div class='google-style'><div class='header'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><div class='contact'><span contenteditable='true' data-field='email'>{{Email}}</span> | <span contenteditable='true' data-field='phone'>{{Phone}}</span> | <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='section'><div class='section-title'>Education</div><div class='row'><div class='left'><strong contenteditable='true' data-field='school'>{{School}}</strong> &mdash; <span contenteditable='true' data-field='degree'>{{Degree}}</span></div><div class='right'><span contenteditable='true' data-field='duration'>{{Duration}}</span> (CGPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span>)</div></div></div><div class='section'><div class='section-title'>Projects</div><div class='project-header'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong> &bull; <span contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span></div><p contenteditable='true' data-field='projectText' class='bullet-text'>{{ProjectText}}</p></div><div class='section'><div class='section-title'>Skills</div><div class='skills-grid'><div><strong>Languages:</strong> <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div><strong>Frameworks:</strong> <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span></div><div><strong>Tools:</strong> <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='section'><div class='section-title'>Certifications</div><p contenteditable='true' data-field='certifications' class='cert-text'>{{Certifications}}</p></div></div>",
                CssLayout = ".google-style { font-family: 'Arial', sans-serif; color: #000000; line-height: 1.35; padding: 15px; } .google-style .header { text-align: center; margin-bottom: 12px; } .google-style h1 { font-size: 20px; font-weight: 700; margin: 0; } .google-style .contact { font-size: 10px; color: #222222; margin-top: 4px; } .google-style .section { margin-top: 12px; } .google-style .section-title { font-size: 11px; font-weight: 700; text-transform: uppercase; color: #000000; border-bottom: 1px solid #000000; padding-bottom: 1px; margin-bottom: 4px; } .google-style .bullet-text, .google-style .cert-text { font-size: 10.5px; color: #222222; margin: 0; white-space: pre-wrap; } .google-style .row { display: flex; justify-content: space-between; font-size: 10.5px; } .google-style .skills-grid { font-size: 10.5px; display: flex; flex-direction: column; gap: 2px; } .google-style .project-header { display: flex; justify-content: space-between; font-weight: 700; font-size: 10.5px; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000008"),
                Name = "Product Manager",
                Category = "Product & Business",
                Description = "Modern split-panel layout with top decorative banner, personal profile left panel, and light-grey background right experience section.",
                HeaderLayout = "product",
                Sections = "summary,experience,education,projects,skills,certifications",
                ThemeJson = "{\"primaryColor\":\"#1e293b\",\"accentColor\":\"#64748b\",\"font\":\"Inter\",\"accentStyle\":\"split-banner\",\"sectionSpacing\":\"normal\",\"bulletStyle\":\"star\"}",
                IsATSFriendly = true,
                HasSidebar = true,
                PreviewColor = "#1e293b",
                Tags = "Product,MBA,Business",
                HtmlLayout = "<div class='product-manager-premium'><div class='header-banner'><div class='banner-overlay'><div class='banner-left'><div class='banner-avatar-container'><img src='{{ProfilePhoto}}' class='banner-avatar' alt='Profile Photo' /></div></div><div class='banner-right'><h1 contenteditable='true' data-field='name' class='name-banner'>{{Name}}</h1><h2 contenteditable='true' data-field='role' class='role-banner'>{{Role}}</h2></div></div></div><div class='content-split'><div class='left-panel'><div class='panel-section'><h3 class='panel-title'>Personal Profile</h3><p contenteditable='true' data-field='summary' class='panel-text'>{{Summary}}</p></div><div class='panel-section'><h3 class='panel-title'>Contact</h3><div class='contact-item'><strong>Email:</strong> <span contenteditable='true' data-field='email'>{{Email}}</span></div><div class='contact-item'><strong>Phone:</strong> <span contenteditable='true' data-field='phone'>{{Phone}}</span></div><div class='contact-item'><strong>LinkedIn:</strong> <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div></div><div class='panel-section'><h3 class='panel-title'>Education</h3><div class='edu-panel-item'><strong contenteditable='true' data-field='school'>{{School}}</strong><div contenteditable='true' data-field='degree'>{{Degree}}</div><div class='edu-meta'><span contenteditable='true' data-field='duration'>{{Duration}}</span> &bull; GPA: <span contenteditable='true' data-field='cgpa'>{{CGPA}}</span></div></div></div></div><div class='right-panel-grey'><div class='panel-section'><h3 class='panel-title-dark'>Skills</h3><div class='skills-bullets'><div><strong>Languages:</strong> <span contenteditable='true' data-field='languages'>{{Languages}}</span></div><div><strong>Frameworks:</strong> <span contenteditable='true' data-field='frameworks'>{{Frameworks}}</span></div><div><strong>Tools:</strong> <span contenteditable='true' data-field='tools'>{{Tools}}</span></div></div></div><div class='panel-section'><h3 class='panel-title-dark'>Work Experience</h3><div class='exp-panel-item'><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong><span class='date-right' contenteditable='true' data-field='projectDate'>{{ProjectDate}}</span><p contenteditable='true' data-field='projectText' class='bullet-text-dark'>{{ProjectText}}</p></div></div><div class='panel-section'><h3 class='panel-title-dark'>Certifications</h3><p contenteditable='true' data-field='certifications' class='bullet-text-dark'>{{Certifications}}</p></div></div></div></div>",
                CssLayout = ".product-manager-premium { font-family: 'Inter', sans-serif; color: #334155; min-height: 297mm; display: flex; flex-direction: column; background: #ffffff; } .product-manager-premium .header-banner { height: 110px; background: linear-gradient(135deg, rgba(30, 41, 59, 0.9) 0%, rgba(15, 23, 42, 0.95) 100%), url('https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&q=80&w=600'); background-size: cover; background-position: center; position: relative; color: white; } .product-manager-premium .banner-overlay { display: flex; align-items: center; height: 100%; padding: 0 25px; gap: 20px; } .product-manager-premium .banner-left { width: 25%; display: flex; justify-content: center; } .product-manager-premium .banner-avatar-container { width: 90px; height: 90px; border-radius: 50%; overflow: hidden; border: 3px solid #ffffff; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); margin-top: 30px; z-index: 10; background: white; } .product-manager-premium .banner-avatar { width: 100%; height: 100%; object-fit: cover; } .product-manager-premium .banner-right { width: 75%; padding-top: 10px; } .product-manager-premium .name-banner { font-size: 24px; font-weight: 800; text-transform: uppercase; color: white; margin: 0; letter-spacing: 1px; } .product-manager-premium .role-banner { font-size: 11px; font-weight: 600; color: #94a3b8; text-transform: uppercase; margin-top: 4px; letter-spacing: 2px; } .product-manager-premium .content-split { display: flex; flex: 1; } .product-manager-premium .left-panel { width: 35%; padding: 45px 20px 25px 20px; display: flex; flex-direction: column; gap: 20px; border-right: 1px solid #e2e8f0; } .product-manager-premium .panel-section { display: flex; flex-direction: column; } .product-manager-premium .panel-title { font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 1px; color: #1e293b; border-bottom: 2px solid #1e293b; padding-bottom: 4px; margin: 0 0 10px 0; } .product-manager-premium .panel-text { font-size: 11px; color: #475569; line-height: 1.5; text-align: justify; margin: 0; white-space: pre-wrap; } .product-manager-premium .contact-item { font-size: 10.5px; color: #475569; margin-top: 4px; word-break: break-all; } .product-manager-premium .edu-panel-item { display: flex; flex-direction: column; gap: 2px; font-size: 10.5px; color: #475569; } .product-manager-premium .edu-meta { font-size: 9.5px; color: #64748b; } .product-manager-premium .right-panel-grey { width: 65%; background: #f8fafc; padding: 25px 20px; display: flex; flex-direction: column; gap: 20px; } .product-manager-premium .panel-title-dark { font-size: 11px; font-weight: 700; text-transform: uppercase; letter-spacing: 1px; color: #475569; border-bottom: 2px solid #cbd5e1; padding-bottom: 4px; margin: 0 0 10px 0; } .product-manager-premium .skills-bullets { font-size: 11px; display: flex; flex-direction: column; gap: 4px; color: #475569; } .product-manager-premium .exp-panel-item { display: flex; flex-direction: column; gap: 2px; font-size: 11px; } .product-manager-premium .date-right { font-size: 10px; color: #64748b; margin-bottom: 4px; } .product-manager-premium .bullet-text-dark { font-size: 11px; color: #475569; line-height: 1.5; margin: 0; white-space: pre-wrap; }",
                JsonSchema = "{}"
            },
            new ResumeTemplate
            {
                Id = Guid.Parse("11111111-0000-0000-0000-000000000009"),
                Name = "Jonathan Christensen",
                Category = "Executive Editorial",
                Description = "Elegant corporate layout featuring circular profile photo, centered Name/Role, grey horizontal contact strip, 4-column skills matrix, and Georgia serif typography.",
                HeaderLayout = "editorial",
                Sections = "summary,skills,experience,education,certifications",
                ThemeJson = "{\"primaryColor\":\"#1e293b\",\"accentColor\":\"#f1f5f9\",\"font\":\"Georgia\",\"accentStyle\":\"none\",\"sectionSpacing\":\"normal\",\"bulletStyle\":\"bullet\"}",
                IsATSFriendly = true,
                HasSidebar = false,
                PreviewColor = "#1a1a1a",
                Tags = "ATS Friendly,Editorial,Executive",
                HtmlLayout = "<div class='executive-editorial-cv'><div class='header'><div class='header-left'><h1 contenteditable='true' data-field='name'>{{Name}}</h1><h2 contenteditable='true' data-field='role'>{{Role}}</h2></div><div class='header-right'><div class='avatar-container'><img src='{{ProfilePhoto}}' class='avatar' alt='Profile Photo' onerror=\"this.src='https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&q=80&w=150'\" /></div></div></div><div class='contact-strip'><span contenteditable='true' data-field='phone'>{{Phone}}</span> | <span contenteditable='true' data-field='email'>{{Email}}</span> | <span contenteditable='true' data-field='address'>123 Anywhere St., City</span> | <span contenteditable='true' data-field='linkedin'>{{Linkedin}}</span></div><div class='section'><div class='section-title'>PROFESSIONAL PROFILE</div><p contenteditable='true' data-field='summary' class='profile-text'>{{Summary}}</p></div><div class='section'><div class='section-title'>SKILLS & EXPERTISE</div><div class='skills-4col'><div class='col'><div contenteditable='true' class='skill-item'>Market Research</div><div contenteditable='true' class='skill-item'>Leadership</div><div contenteditable='true' class='skill-item'>Customer Service</div></div><div class='col'><div contenteditable='true' class='skill-item'>Marketing Analytics</div><div contenteditable='true' class='skill-item'>Time Management</div><div contenteditable='true' class='skill-item'>Problem-Solving</div></div><div class='col'><div contenteditable='true' class='skill-item'>Digital Marketing</div><div contenteditable='true' class='skill-item'>Effective Communication</div><div contenteditable='true' class='skill-item'>Skill Development</div></div><div class='col'><div contenteditable='true' class='skill-item'>Problem-Solving</div><div contenteditable='true' class='skill-item'>Critical Thinking</div><div contenteditable='true' class='skill-item'>Strategic Planning</div></div></div></div><div class='section'><div class='section-title'>WORK EXPERIENCE</div><div class='exp-item'><div class='exp-header'><div><strong contenteditable='true' data-field='projectTitle'>{{ProjectTitle}}</strong></div><div contenteditable='true' data-field='projectDate'>{{ProjectDate}}</div></div><p contenteditable='true' data-field='projectText' class='profile-text'>{{ProjectText}}</p></div></div></div>",
                CssLayout = ".executive-editorial-cv { font-family: 'Georgia', serif; color: #2c3e50; line-height: 1.4; padding: 20px; } .executive-editorial-cv .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; } .executive-editorial-cv .header-left h1 { font-family: 'Georgia', serif; font-size: 26px; font-weight: normal; letter-spacing: 1px; margin: 0; color: #1a1a1a; text-transform: uppercase; } .executive-editorial-cv .header-left h2 { font-family: 'Arial', sans-serif; font-size: 11px; font-weight: 600; color: #666666; margin-top: 5px; letter-spacing: 2px; text-transform: uppercase; } .executive-editorial-cv .avatar-container { width: 90px; height: 90px; border-radius: 50%; overflow: hidden; box-shadow: 0 1px 3px rgba(0,0,0,0.1); } .executive-editorial-cv .avatar { width: 100%; height: 100%; object-fit: cover; } .executive-editorial-cv .contact-strip { background: #f1f5f9; font-family: 'Arial', sans-serif; font-size: 9.5px; color: #475569; padding: 6px 12px; text-align: center; letter-spacing: 0.5px; margin-bottom: 16px; } .executive-editorial-cv .section { margin-top: 16px; } .executive-editorial-cv .section-title { font-family: 'Arial', sans-serif; font-size: 11px; font-weight: 700; color: #1e293b; border-bottom: 1px solid #94a3b8; padding-bottom: 4px; margin-bottom: 8px; letter-spacing: 1px; text-transform: uppercase; } .executive-editorial-cv .profile-text { font-size: 11px; color: #334155; text-align: justify; margin: 0; line-height: 1.5; white-space: pre-wrap; } .executive-editorial-cv .skills-4col { display: flex; justify-content: space-between; } .executive-editorial-cv .skills-4col .col { width: 23%; display: flex; flex-direction: column; gap: 4px; } .executive-editorial-cv .skill-item { font-family: 'Arial', sans-serif; font-size: 10.5px; color: #334155; } .executive-editorial-cv .exp-item { display: flex; flex-direction: column; gap: 4px; } .executive-editorial-cv .exp-header { display: flex; justify-content: space-between; font-family: 'Arial', sans-serif; font-size: 11.5px; font-weight: 700; color: #1e293b; }",
                JsonSchema = "{}"
            }
        };

        private async Task SeedTemplatesIfNeededAsync()
        {
            var count = await _context.ResumeTemplates.CountAsync();
            if (count < _seedTemplates.Count)
            {
                // Remove all and re-seed to keep in sync
                var existing = await _context.ResumeTemplates.ToListAsync();
                _context.ResumeTemplates.RemoveRange(existing);
                await _context.SaveChangesAsync();
                _context.ResumeTemplates.AddRange(_seedTemplates);
                await _context.SaveChangesAsync();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            await SeedTemplatesIfNeededAsync();
            var templates = await _context.ResumeTemplates
                .Select(t => new
                {
                    id = t.Id,
                    name = t.Name,
                    category = t.Category,
                    description = t.Description,
                    headerLayout = t.HeaderLayout,
                    sections = t.Sections.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                    themeJson = t.ThemeJson,
                    isATSFriendly = t.IsATSFriendly,
                    hasSidebar = t.HasSidebar,
                    previewColor = t.PreviewColor,
                    tags = t.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                    htmlLayout = t.HtmlLayout,
                    cssLayout = t.CssLayout,
                    jsonSchema = t.JsonSchema
                })
                .ToListAsync();

            return Ok(templates);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            await SeedTemplatesIfNeededAsync();
            var t = await _context.ResumeTemplates.FindAsync(id);
            if (t == null) return NotFound();

            return Ok(new
            {
                id = t.Id,
                name = t.Name,
                category = t.Category,
                description = t.Description,
                headerLayout = t.HeaderLayout,
                sections = t.Sections.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                themeJson = t.ThemeJson,
                isATSFriendly = t.IsATSFriendly,
                hasSidebar = t.HasSidebar,
                previewColor = t.PreviewColor,
                tags = t.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                htmlLayout = t.HtmlLayout,
                cssLayout = t.CssLayout,
                jsonSchema = t.JsonSchema
            });
        }
    }
}
