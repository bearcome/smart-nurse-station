using Microsoft.EntityFrameworkCore;
using SmartNurseStation.Common;
using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.DBModel;
using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.DBModel.TagTemplate;

namespace SmartNurseStation.DBUtility
{
    public class SmartNStationContext : DbContext
    {
#pragma warning disable CS8618
        public SmartNStationContext(DbContextOptions<SmartNStationContext> options) : base(options)
        {

        }
#pragma warning restore CS8618// 将 null 字面量或可能为 null 的值转换为非 null 类型。

        //mysql
        //"server=localhost;port=3306;database=wordpress;uid=XXXXX;pwd=XXXXX"

        public virtual DbSet<Patient> Patient { get; set; }
        public virtual DbSet<Room> Room { get; set; }
        public virtual DbSet<Bed> Bed { get; set; }
        public virtual DbSet<Department> Department { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<Group> Group { get; set; }
        public virtual DbSet<GroupBed> GroupBed { get; set; }
        
        public virtual DbSet<MedicalAdvice> MedicalAdvice { get; set; }
        public virtual DbSet<InfusionPumpThreshold> InfusionPumpThreshold { get; set; }
        
        public virtual DbSet<PatientTemperature> PatientTemperature { get; set; }

        public virtual DbSet<NursingItem> NursingItem { get; set; }
        public virtual DbSet<AllergyItem> AllergyItem { get; set; }
        public virtual DbSet<DietItem> DietItem { get; set; }
        //public virtual DbSet<CareLevelConfig> CareLevelConfig { get; set; }
        public virtual DbSet<CatWatch> CatWatch { get; set; }
        public virtual DbSet<Nurse> Nurse { get; set; }
        public virtual DbSet<NurseDuty> NurseDuty { get; set; }
        public virtual DbSet<Notice> Notice { get; set; }
        public virtual DbSet<Template> Template { get; set; }
        public virtual DbSet<TextArea> TextArea { get; set; }
        public virtual DbSet<EnumableTextArea> EnumableTextArea { get; set; }
        public virtual DbSet<ImageArea> ImageArea { get; set; }
        public virtual DbSet<QrcodeArea> QrcodeArea { get; set; }
        public virtual DbSet<LineArea> LineArea { get; set; }

        public virtual DbSet<InfusionPump> InfusionPump { get; set; }
        public virtual DbSet<PatientInfusionPumpRel> PatientInfusionPumpRel { get; set; }
        public virtual DbSet<NursingShiftRecord> NursingShiftRecord { get; set; }
        public virtual DbSet<BedInfusionPumpDef> BedInfusionPumpDef { get; set; }
        public virtual DbSet<EStation> EStation { get; set; }
        public virtual DbSet<Etag> Etag { get; set; }

        public virtual DbSet<EtagBindRel> EtagBindRel { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var nameList = new List<string>() {
            "张伟",
            "王伟",
            "王芳",
            "张敏张敏",
            "王丽丽",
            "王敏敏敏敏",
            "王勇王勇王勇王勇",
            "李静静",
            "李静静",
            "王磊",
            "张勇",
            "张丽丽",
            "张静",
            "李军军",
            "王艳",
            "张敏",
            "王丽",
            "王敏",
            "王勇",
            "张磊",
            "李娟",
            "李明",
            "王娟",
            "刘敏",
            "王平",
            "王军",
            "张涛",
            "王超",
            "王秀",
            "李丽",
            "王杰"
            };


          
            var random = new Random();
            var deptList = new List<Department>();
            deptList.Add(new Department() { DepartmentId = Guid.NewGuid(), DeptmentName = "县医院" });
            deptList.Add(new Department() { DepartmentId = Guid.NewGuid(), DeptmentName = "急诊科", ParentId = deptList[0].DepartmentId,Director="李科长", HeadNurse="马护士" });
           

            var patientList = new List<Patient>();
            var inufsionPumpList = new List<InfusionPump>();
            var patientPumpRelList = new List<PatientInfusionPumpRel>();
            var bedList = new List<Bed>();
            var medicalAdviceList = new List<MedicalAdvice>();
            var group = new Group { DepartmentId=deptList[1].DepartmentId, GroupId=Guid.NewGuid(), Description="全科室", GroupName="全科室" };
            var group1 = new Group { DepartmentId = deptList[1].DepartmentId, GroupId = Guid.NewGuid(), Description = "科室偶数", GroupName = "科室偶数床位" };
            var groupBedList = new List<GroupBed>();

            var userList = new List<User>();
            var user = new User { UserId = Guid.NewGuid(), RoleId = Role.Admin.RoleId, UserName = "admin", GroupId = group.GroupId, RealName = "张三", UserPassword = new MD5Helper().Encypt("Test123"), DepartmentId = deptList[1].DepartmentId };
            userList.Add(user);
            var superAdmin = new User { UserId = Guid.NewGuid(), UserName = "superAdmin", RoleId = Role.SysAdmin.RoleId, DepartmentId = deptList[0].DepartmentId, RealName = "超管", UserPassword = new MD5Helper().Encypt("Test123") };
            userList.Add(superAdmin);

            var roomList = new List<Room>();
            for (int r = 0; r < 7; r++)
            {
                var room = new Room { RoomId = Guid.NewGuid(), RoomNO = $"10{r + 1}", DepartmentId = deptList[1].DepartmentId };
                roomList.Add(room);
                for (int i = 0; i < 3; i++)
                {
                    var bed = new DBModel.Bed() { BedId = Guid.NewGuid(), BedNO = $"{r * 3 + i + 1:00}", RoomId = room.RoomId, CallNO = r * 3 + i+1 };
                    groupBedList.Add(new DBModel.GroupBed { GroupId=group.GroupId, BedId=bed.BedId, GroupBedId=Guid.NewGuid() });
                    if (bed.CallNO % 2 == 0)
                    {
                        groupBedList.Add(new DBModel.GroupBed { GroupId = group1.GroupId, BedId = bed.BedId, GroupBedId = Guid.NewGuid() });
                    }
                    bedList.Add(bed);
                    var patient = new Patient()
                    {
                        PatientId = Guid.NewGuid(),
                        Birthday = new DateTime(1990, 3, i + 1),
                        Gender = (Common.EnumModel.GenderEnum)random.Next(1, 3),
                        PatientName = nameList[r * 3 + i],
                        DepartmentId = deptList[1].DepartmentId,
                        Age = i + 20,
                        CareLevel = (CareLevelEnum)random.Next(1, 5),
                        BedId = bed.BedId,
                        InHospitalDate = DateTime.Now.AddDays(-i),
                        PatientState = Common.EnumModel.PatientStateEnum.InHospital,
                        Allergy = "青霉素过敏",
                        DietTags = "低盐,低糖",
                        MainDoctor = "张主任",
                        MainNurse = "李护士",
                        NursingTags = "防脱管,防跌倒,防压疮,防坠床",
                        MedicalInsurance = (MedicalInsuranceEnum)random.Next(0, 3),
                        HisPatientNO = $"asdasdd{i:D2}",
                        Encounter = "肺炎",
                    };
                    patientList.Add(patient);

                    var pump = new InfusionPump { DepartmentId = deptList[1].DepartmentId, PumpModel= PumpModelEnum.Pump900, InfusionPumpId = Guid.NewGuid(), NetId = (byte)(r * 3 + i + 1), PumpName = $"输液泵{(r * 3 + i + 1)}"};
                    inufsionPumpList.Add(pump);
                    patientPumpRelList.Add (new PatientInfusionPumpRel { PumpNetId = pump.NetId, PatientId = patient.PatientId, InfusionPumpId= pump.InfusionPumpId });
                    medicalAdviceList.Add(new MedicalAdvice() { MedicalAdviceId = Guid.NewGuid(), PatientId = patient.PatientId, CreateTime = DateTime.Now, AdviceContent = "多喝热水，清淡饮食" });
                }
            }







            modelBuilder.Entity<Patient>(entity =>
            {
                entity.Property(p => p.PatientId).HasConversion<string>();
                entity.Property(p => p.BedId).HasConversion<string>();
                entity.Property(p => p.DepartmentId).HasConversion<string>();
                entity.HasData(patientList);
            });
            modelBuilder.Entity<PatientTemperature>(entity =>
            {
                entity.Property(p => p.PatientId).HasConversion<string>();
                entity.Property(p => p.PatientTemperatureId).HasConversion<string>();
            });




           
            modelBuilder.Entity<Room>(entity =>
            {
                entity.Property(d => d.RoomId).HasConversion<string>();
                entity.Property(d => d.DepartmentId).HasConversion<string>();
                entity.HasData(roomList);
            });
            modelBuilder.Entity<Bed>(entity =>
            {
                entity.Property(d => d.BedId).HasConversion<string>();
                entity.HasData(bedList);
            });
            modelBuilder.Entity<Department>(entity =>
            {
                entity.Property(d => d.DepartmentId).HasConversion<string>();
                entity.Property(d => d.ParentId).HasConversion<string>();
                entity.HasData(deptList);
            });



            modelBuilder.Entity<InfusionPumpThreshold>(entity =>
            {
                entity.Property(s => s.InfusionThresholdId).HasConversion<string>();
                entity.HasData(
                    new InfusionPumpThreshold { InfusionThresholdId = Guid.NewGuid(), WeightThreshold = 25 },
                    new InfusionPumpThreshold { InfusionThresholdId = Guid.NewGuid(), WeightThreshold = 20 },
                    new InfusionPumpThreshold { InfusionThresholdId = Guid.NewGuid(), WeightThreshold = 10 });
            });
            

            modelBuilder.Entity<MedicalAdvice>(entity =>
            {
                entity.Property(m => m.MedicalAdviceId).HasConversion<string>();
                entity.Property(m => m.PatientId).HasConversion<string>();
                entity.HasData(medicalAdviceList);
            });



            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(p => p.UserId).HasConversion<string>();
                entity.Property(p => p.RoleId).HasConversion<string>();
                entity.HasIndex(p => p.UserName).IsUnique();
                entity.Property(p => p.DepartmentId).HasConversion<string>();
                entity.HasData(userList);
            });

            modelBuilder.Entity<Group>(entity =>
            {
                entity.Property(p => p.GroupId).HasConversion<string>();
                entity.Property(p => p.DepartmentId).HasConversion<string>();
                entity.HasData(group,group1);
            });
            modelBuilder.Entity<GroupBed>(entity =>
            {
                entity.Property(p => p.GroupId).HasConversion<string>();
                entity.Property(p => p.BedId).HasConversion<string>();
                entity.Property(p => p.GroupBedId).HasConversion<string>();
                entity.HasData(groupBedList);
            });
            modelBuilder.Entity<CatWatch>(entity =>
            {
                entity.HasData(
                    new CatWatch { CatWatchId = "1238001", WatchAlias = "测试腕表1", DepartmentId = deptList[1].DepartmentId, GroupId = group.GroupId },
                    new CatWatch { CatWatchId = "1238002", WatchAlias = "测试腕表2", DepartmentId = deptList[1].DepartmentId, GroupId = group1.GroupId });
            });

           
            List<TextArea> textAreaList = new List<TextArea>();
            List<EnumableTextArea> enumableTextAreaList = new List<EnumableTextArea>();
            List<ImageArea> imageAreaList = new List<ImageArea>();
            List<QrcodeArea> qrcodeAreaList = new List<QrcodeArea>();
            List<LineArea> lineAreaList = new List<LineArea>();

            Template template2 = new Template
            {
                TemplateId = Guid.NewGuid(),
                Height = 480,
                Width = 800,
                TemplateName = "7.55Template左中右"
            };
            {
                int areaId = 1;
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Department)}.{nameof(DBModel.Department.DeptmentName)}",
                    PositionX = 0,
                    PositionY = 0,
                    Height = 48,
                    Width = 270,
                    FontSize = 28,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Black,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0000,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Department)}.{nameof(DBModel.Department.Director)}",
                    PositionX = 0,
                    PositionY = 48,
                    Height = 48,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Department)}.{nameof(DBModel.Department.HeadNurse)}",
                    PositionX = 0,
                    PositionY = 96,
                    Height = 48,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainDoctor)}",
                    PositionX = 0,
                    PositionY = 96+48,
                    Height = 48,
                    Width = 270,
                    FontSize = 24,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 0,
                    PositionY = 96 + 48+48,
                    Height = 48,
                    Width = 270,
                    FontSize = 24,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.CareLevel)}",
                    PositionX = 0,
                    PositionY = 96 + 48 + 48+48,
                    Height = 240,
                    Width = 90,
                    FontSize = 28,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0001,
                    Margin = 5
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Allergy)}",
                    PositionX = 90,
                    PositionY = 96 + 48 + 48 + 48,
                    Height = 240,
                    Width = 90,
                    FontSize = 28,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0001,
                    Margin = 5,
                     EnumabelValueIndex = 0
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Allergy)}",
                    PositionX = 90+90,
                    PositionY = 96 + 48 + 48 + 48,
                    Height = 240,
                    Width = 90,
                    FontSize = 28,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0000,
                    Margin = 5,
                    EnumabelValueIndex = 1
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Bed)}.{nameof(DBModel.Bed.BedNO)}",
                    PositionX = 270,
                    PositionY = 0,
                    Height = 80,
                    Width = 260,
                    FontSize = 36,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0100,
                    Margin = 5
                });
                qrcodeAreaList.Add(new DBModel.TagTemplate.QrcodeArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientId)}",
                    PositionX = 270,
                    PositionY = 80,
                    Height = 250,
                    Width = 260,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0100,
                    PixelsPerModule = 7
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientName)}",
                    PositionX = 270,
                    PositionY = 80 + 250,
                    Height = 70,
                    Width = 260,
                    FontSize = 28,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0100,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Gender)}",
                    PositionX = 270,
                    PositionY = 80 + 250+70,
                    Height = 40,
                    Width = 130,
                    FontSize = 20,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0100,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Age)}",
                    PositionX = 270 + 130,
                    PositionY = 80 + 250 + 70,
                    Height = 40,
                    Width = 130,
                    FontSize = 20,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0000,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.InHospitalDate)}",
                    PositionX = 270 ,
                    PositionY = 80 + 250 + 70+40,
                    Height = 40,
                    Width = 130,
                    FontSize = 16,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0100,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.HisPatientNO)}",
                    PositionX = 270+130,
                    PositionY = 80 + 250 + 70 + 40,
                    Height = 40,
                    Width = 130,
                    FontSize = 16,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0000,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = "",
                    DefValue="注意事项",
                    PositionX = 270 + 260,
                    PositionY = 0,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 0,
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60*2,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 1,
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60 * 3,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 2,
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60 * 4,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 3
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60 * 5,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 4
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60 * 6,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 5
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,
                    TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 270 + 260,
                    PositionY = 60 * 7,
                    Height = 60,
                    Width = 270,
                    FontSize = 26,
                    TemplateId = template2.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 6
                });
            }

            Template template3 = new Template
            {
                TemplateId = Guid.NewGuid(),
                Height = 480,
                Width = 800,
                TemplateName = "7.55Template"
            };
            {
                int areaId = 1;
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Department)}.{nameof(DBModel.Department.DeptmentName)}",
                    PositionX = 0,
                    PositionY = 0,
                    Height = 50,
                    Width = 310,
                    FontSize = 28,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainDoctor)}",
                    PositionX = 0,
                    PositionY = 50,
                    Height = 45,
                    Width = 310,
                    FontSize = 26,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5,
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = true,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 0,
                    PositionY = 95,
                    Height = 45,
                    Width = 310,
                    FontSize = 26,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"",
                    DefValue = "入院日期",
                    PositionX = 0,
                    PositionY = 140,
                    Height = 90,
                    Width = 100,
                    FontSize = 23,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0011,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.InHospitalDate)}",
                    PositionX = 100,
                    PositionY = 140,
                    Height = 90,
                    Width = 210,
                    FontSize = 23,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientName)}",
                    PositionX = 0,
                    PositionY = 185 + 45,
                    Height = 60,
                    Width = 155,
                    FontSize = 28,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0011,
                    Margin = 5,
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Gender)}",
                    PositionX = 155,
                    PositionY = 185 + 45,
                    Height = 30,
                    Width = 155,
                    FontSize = 20,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5,
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Age)}",
                    PositionX = 155,
                    PositionY = 185 + 45 + 30,
                    Height = 30,
                    Width = 155,
                    FontSize = 20,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0010,
                    Margin = 5,
                });

                qrcodeAreaList.Add(new DBModel.TagTemplate.QrcodeArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientId)}",
                    PositionX = 0 ,
                    PositionY = 185 + 45 + 60 ,
                    Height = 480 - 185 - 45 - 60,
                    Width = 310,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.White,
                    Border = 0b0011,
                    PixelsPerModule = 5
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.CareLevel)}",
                    PositionX = 310,
                    PositionY = 0,
                    Height = 80,
                    Width = 490,
                    FontSize = 40,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                });

                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    IsShowLabel = false,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.DietTags)}",
                    PositionX = 310,
                    PositionY = 80,
                    Height = 80,
                    Width = 490,
                    FontSize = 40,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Allergy)}",
                    PositionX = 310,
                    PositionY = 80 + 80,
                    Height = 80,
                    Width = 490,
                    FontSize = 40,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = false,
                    Border = 0b0110,
                    Margin = 5,
                    EnumabelValueIndex = 0
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 0
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 1
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 2
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70 + 70 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 3
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70 + 70 + 70 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 4
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70 + 70 + 70 + 70 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 5
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 310 + 70 + 70 + 70 + 70 + 70 + 70,
                    PositionY = 80 + 80 + 80,
                    Height = 240,
                    Width = 70,
                    FontSize = 38,
                    TemplateId = template3.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    IsFontBold = true,
                    Border = 0b0100,
                    Margin = 5,
                    EnumabelValueIndex = 6
                });
               
            }

            Template template4 = new Template
            {
                TemplateId = Guid.NewGuid(),
                Height = 300,
                Width = 400,
                TemplateName = "4.2Template"
            };
            {
                int areaId = 1;
                qrcodeAreaList.Add(new DBModel.TagTemplate.QrcodeArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientId)}",
                    PositionX = 0,
                    PositionY = 0,
                    Height = 100,
                    Width = 100,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0011,
                    PixelsPerModule = 3
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.PatientName)}",
                    PositionX = 100,
                    PositionY = 0,
                    Height = 50,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0101,
                    FontSize = 28,
                    IsFontBold = true,
                    Margin=5,
                    IsShowLabel=false
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Gender)}",
                    PositionX = 100,
                    PositionY = 50,
                    Height = 50,
                    Width = 70,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0100,
                    FontSize = 24,
                    IsFontBold = true,
                    Margin = 5,
                    IsShowLabel = false
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Age)}",
                    PositionX = 170,
                    PositionY = 50,
                    Height = 50,
                    Width = 70,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 24,
                    IsFontBold = true,
                    Margin = 5,
                    IsShowLabel = false
                });
                imageAreaList.Add(new DBModel.TagTemplate.ImageArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = "",
                    PositionX = 240+3,
                    PositionY = 0,
                    Height = 50,
                    Width = 40,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0000,
                    Path= "doctor.bmp"
                });
                imageAreaList.Add(new DBModel.TagTemplate.ImageArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = "",
                    PositionX = 240,
                    PositionY = 50,
                    Height = 50,
                    Width = 40,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0000,
                    Path = "nurser.bmp"
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainDoctor)}",
                    PositionX = 280,
                    PositionY = 0,
                    Height = 50,
                    Width = 120,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0000,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = false
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 280,
                    PositionY = 50,
                    Height = 50,
                    Width = 120,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0000,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = false
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.CareLevel)}",
                    PositionX = 0,
                    PositionY = 100,
                    Height = 50,
                    Width = 200,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1011,
                    FontSize = 24,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = false
                });
                
                imageAreaList.Add(new DBModel.TagTemplate.ImageArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 0,
                    PositionY = 150,
                    Height = 150,
                    Width = 60,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0011,
                    Path="warn.bmp"
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 60,
                    PositionY = 150,
                    Height = 30,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 0
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 60,
                    PositionY = 180,
                    Height = 30,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 1
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 60,
                    PositionY = 210,
                    Height = 30,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 2
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    TemplateAreaId = Guid.NewGuid(),
                    Sort = areaId++,
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 60,
                    PositionY = 240,
                    Height = 30,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 3
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.NursingTags)}",
                    PositionX = 60,
                    PositionY = 270,
                    Height = 30,
                    Width = 140,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0001,
                    FontSize = 22,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 4
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.HisPatientNO)}",
                    PositionX = 200,
                    PositionY = 100,
                    Height = 35,
                    Width = 200,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1000,
                    FontSize = 14,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = true,
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.InHospitalDate)}",
                    PositionX = 200,
                    PositionY = 135,
                    Height = 35,
                    Width = 200,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Black,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b0000,
                    FontSize = 14,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = true
                });
                imageAreaList.Add(new DBModel.TagTemplate.ImageArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 200,
                    PositionY = 170,
                    Height = 65,
                    Width = 65,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1000,
                    Path = "diet.bmp"
                });
                textAreaList.Add(new DBModel.TagTemplate.TextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.DietTags)}",
                    PositionX = 265,
                    PositionY = 170,
                    Height = 65,
                    Width = 135,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.White,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1000,
                    FontSize = 20,
                    IsFontBold = false,
                    Margin = 5,
                    IsShowLabel = false
                });
                imageAreaList.Add(new DBModel.TagTemplate.ImageArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.MainNurse)}",
                    PositionX = 200,
                    PositionY = 235,
                    Height = 65,
                    Width = 65,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.Red,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1000,
                    Path = "pill.bmp"
                });
                enumableTextAreaList.Add(new DBModel.TagTemplate.EnumableTextArea
                {
                    Sort = areaId++,TemplateAreaId = Guid.NewGuid(),
                    ItemKey = $"{nameof(DBModel.Patient)}.{nameof(DBModel.Patient.Allergy)}",
                    PositionX = 265,
                    PositionY = 235,
                    Height = 65,
                    Width = 135,
                    TemplateId = template4.TemplateId,
                    ForegroundColor = TagColorEnum.White,
                    BackgroundColor = TagColorEnum.Red,
                    BorderColor = TagColorEnum.Black,
                    Border = 0b1000,
                    FontSize = 18,
                    IsFontBold = false,
                    Margin = 5,
                    EnumabelValueIndex = 0
                });
            }


            List<NursingItem> nursingItemList = new List<NursingItem>();
            {
                var nursingItem1 = new NursingItem { ItemId = Guid.NewGuid(), ItemText = "防脱管" };
                var nursingItem2 = new NursingItem { ItemId = Guid.NewGuid(), ItemText = "防跌倒" };
                var nursingItem3 = new NursingItem { ItemId = Guid.NewGuid(), ItemText = "防褥疮" };
                var nursingItem4 = new NursingItem { ItemId = Guid.NewGuid(), ItemText = "防压疮" };
                var nursingItem5 = new NursingItem { ItemId = Guid.NewGuid(), ItemText = "防坠床" };
                nursingItemList.Add(nursingItem1);
                nursingItemList.Add(nursingItem2);
                nursingItemList.Add(nursingItem3);
                nursingItemList.Add(nursingItem4);
                nursingItemList.Add(nursingItem5);
            }
            modelBuilder.Entity<NursingItem>(entity =>
            {
                entity.Property(e => e.ItemId).HasConversion<string>();
                entity.HasData(nursingItemList);
            });

            List<AllergyItem> allergyItemList = new List<AllergyItem>();
            {
                var allergyItem1 = new AllergyItem { ItemId = Guid.NewGuid(), ItemText = "头孢类过敏" };
                var allergyItem2 = new AllergyItem { ItemId = Guid.NewGuid(), ItemText = "青霉素过敏" };
                allergyItemList.Add(allergyItem1);
                allergyItemList.Add(allergyItem2);
            }
            modelBuilder.Entity<AllergyItem>(entity =>
            {
                entity.Property(e => e.ItemId).HasConversion<string>();
                entity.HasData(allergyItemList);
            });


            List<DietItem> dietItemList = new List<DietItem>();
            {
                var dietItem1 = new DietItem { ItemId = Guid.NewGuid(), ItemText = "低盐" };
                var dietItem2 = new DietItem { ItemId = Guid.NewGuid(), ItemText = "低糖" };
                dietItemList.Add(dietItem1);
                dietItemList.Add(dietItem2);
            }
            modelBuilder.Entity<DietItem>(entity =>
            {
                entity.Property(e => e.ItemId).HasConversion<string>();
                entity.HasData(dietItemList);
            });



            modelBuilder.Entity<Notice>(entity =>
            {
                entity.Property(e => e.NoticeId).HasConversion<string>();
            });
            {
                var nurseList = new List<Nurse>();
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(), DepartmentId=deptList[1].DepartmentId,NurseName="卜钰晨"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="曹俊驰"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="孙誉倩"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="韩佳颖"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="马睿婕"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="蒋静一"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="张欣毅"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="李洛奇"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="李星诺"});
                nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="刘欣怡"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="邱家煜"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="孙依林"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="孙艺婷"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="王堃雨"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="王榆皓"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="王在晨"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="徐楚淏"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="杨雨诺"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="张家瑞"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="郭晨熙"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="孙扬扬"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="郑丝渲"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="宋佳桐"});
                //nurseList.Add(new Nurse{NurseId=Guid.NewGuid(),DepartmentId=deptList[1].DepartmentId,NurseName="朱宸妤"});
                //nurseList.Add(new Nurse { NurseId = Guid.NewGuid(), DepartmentId = deptList[1].DepartmentId, NurseName = "王晓乐" });
           

            modelBuilder.Entity<Nurse>(entity =>
            {
                entity.Property(e => e.NurseId).HasConversion<string>();
                entity.HasData(nurseList);
            });
            }
            modelBuilder.Entity<NurseDuty>(entity =>
            {
                entity.Property(e => e.NurseDutyId).HasConversion<string>();
                entity.Property(e => e.NurseId).HasConversion<string>();
            });

            modelBuilder.Entity<InfusionPump>(entity =>
            {
                entity.Property(e => e.InfusionPumpId).HasConversion<string>();
                entity.Property(e => e.DepartmentId).HasConversion<string>();

                entity.HasData(inufsionPumpList);
            });
            modelBuilder.Entity<PatientInfusionPumpRel>(entity =>
            {
                entity.Property(e => e.PumpNetId).HasConversion<string>();
                entity.HasData(patientPumpRelList);
            });

            List<BedInfusionPumpDef> bedpumpList = new List<BedInfusionPumpDef>();
            for (int i =0;i<10;i++)
            {
                bedpumpList.Add(new DBModel.BedInfusionPumpDef { InfusionPumpId= inufsionPumpList[i].InfusionPumpId,  BedId =bedList[i].BedId, PumpNetId = inufsionPumpList[i].NetId });
            }
            modelBuilder.Entity<BedInfusionPumpDef>(entity =>
            {
                entity.Property(e => e.BedId).HasConversion<string>();
                entity.HasData(bedpumpList);
            });

            modelBuilder.Entity<Template>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.HasData(template2,template3, template4);
            });
            modelBuilder.Entity<TextArea>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.Property(e => e.Sort).HasConversion<string>();
                entity.HasData(textAreaList);
            });
            modelBuilder.Entity<EnumableTextArea>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.Property(e => e.Sort).HasConversion<string>();
                entity.HasData(enumableTextAreaList);
            });
            modelBuilder.Entity<QrcodeArea>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.Property(e => e.Sort).HasConversion<string>();
                entity.HasData(qrcodeAreaList);
            });
            modelBuilder.Entity<ImageArea>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.Property(e => e.Sort).HasConversion<string>();
                entity.HasData(imageAreaList);
            });
            modelBuilder.Entity<LineArea>(entity =>
            {
                entity.Property(e => e.TemplateId).HasConversion<string>();
                entity.Property(e => e.Sort).HasConversion<string>();
                entity.HasData(lineAreaList);
            });

            modelBuilder.Entity<NursingShiftRecord>(entity =>
            {
                entity.Property(e => e.ShiftRecordId).HasConversion<string>();
                entity.Property(e => e.UserId).HasConversion<string>();
                entity.Property(e => e.DepartmentId).HasConversion<string>();
            });

            var station1 = new EStation { EStationId = "01", Shopcode = "0001", StationName = "1-10房间" };
            var station2 = new EStation { EStationId = "02", Shopcode = "0001", StationName = "11-20房间" };
            modelBuilder.Entity<EStation>(entity => {
                entity.HasData(station1, station2);
            });

            var etag1 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "29101F92", ETagName = "1床-床头牌", ETagModle = LabelModleEnum.Inch_RBW_7_5_5 };
            var etag2 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "291020A4", ETagName = "2床-床头牌", ETagModle = LabelModleEnum.Inch_RBW_7_5_5 };
            var etag3 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "291020C5", ETagName = "3床-床头牌", ETagModle = LabelModleEnum.Inch_RBW_7_5_5 };
            var etag4 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "29101FE2", ETagName = "4床-床头牌", ETagModle = LabelModleEnum.Inch_RBW_7_5_5 };



            var etag11 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "07112E80", ETagName = "1床-床尾牌", ETagModle = LabelModleEnum.Inch_RBW_4_2 };
            var etag12 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "070D97D7", ETagName = "2床-床尾牌", ETagModle = LabelModleEnum.Inch_RBW_4_2 };
            var etag13 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "07102E38", ETagName = "3床-床尾牌", ETagModle = LabelModleEnum.Inch_RBW_4_2 };
            var etag14 = new Etag { DepartmentId = deptList[1].DepartmentId, ETagId = "07112531", ETagName = "4床-床尾牌", ETagModle = LabelModleEnum.Inch_RBW_4_2 };
            modelBuilder.Entity<Etag>(entity => {
                entity.HasData( etag1, etag2,etag3, etag4, etag11, etag12, etag13, etag14);
            });
            modelBuilder.Entity<EtagBindRel>(entity =>
            {
                entity.Property(e => e.BindTargetId).HasConversion<string>();
                entity.Property(e => e.EtagBindRelId).HasConversion<string>();
                entity.Property(e => e.TemplateId).HasConversion<string>();

                entity.HasData(
                    new EtagBindRel { BindTargetId = bedList[0].BedId, TemplateId = template2.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station1.EStationId, ETagId = etag1.ETagId, EtagTypeEnum= EtagTypeEnum.BedSide },
                    new EtagBindRel { BindTargetId = bedList[1].BedId, TemplateId = template3.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station1.EStationId, ETagId = etag2.ETagId, EtagTypeEnum = EtagTypeEnum.BedSide },
                    new EtagBindRel { BindTargetId = bedList[2].BedId, TemplateId = template2.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station1.EStationId, ETagId = etag3.ETagId, EtagTypeEnum = EtagTypeEnum.BedSide },
                    new EtagBindRel { BindTargetId = bedList[3].BedId, TemplateId = template3.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station1.EStationId, ETagId = etag4.ETagId, EtagTypeEnum = EtagTypeEnum.BedSide },

                    new EtagBindRel { BindTargetId = bedList[0].BedId, TemplateId = template4.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station2.EStationId, ETagId = etag11.ETagId, EtagTypeEnum = EtagTypeEnum.BedTail },
                    new EtagBindRel { BindTargetId = bedList[1].BedId, TemplateId = template4.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station2.EStationId, ETagId = etag12.ETagId, EtagTypeEnum = EtagTypeEnum.BedTail },
                    new EtagBindRel { BindTargetId = bedList[2].BedId, TemplateId = template4.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station2.EStationId, ETagId = etag13.ETagId, EtagTypeEnum = EtagTypeEnum.BedTail },
                    new EtagBindRel { BindTargetId = bedList[3].BedId, TemplateId = template4.TemplateId, EtagBindRelId = Guid.NewGuid(), EStationId = station2.EStationId, ETagId = etag14.ETagId, EtagTypeEnum = EtagTypeEnum.BedTail }
                    );
            });
            base.OnModelCreating(modelBuilder);

        }



    }
}
