using MediatR;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

public class CreateSpecializationCommandHandler
    : IRequestHandler<CreateSpecializationCommand, int>
{
    private readonly ISpecializationRepository
        _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly IFileStorageService _fileStorageService;

    public CreateSpecializationCommandHandler(
        ISpecializationRepository repository,
          IWebHostEnvironment environment,
          IFileStorageService fileStorageService
        )
    {
        _repository = repository;
        _environment = environment;
        _fileStorageService = fileStorageService;
    }

    public async Task<int> Handle(
        CreateSpecializationCommand request,
        CancellationToken cancellationToken)
    {
        //string fileName = "";
        string IconUrlPath = "";
        if (request .IconUrl != null) {
            //   fileName = Guid.NewGuid().ToString()
            //+ Path.GetExtension(request.IconUrl.FileName);

            //  string folderPath = Path.Combine(
            //      _environment.WebRootPath,
            //      "uploads",
            //      "specializations");

            //  Directory.CreateDirectory(folderPath);

            //  string filePath = Path.Combine(folderPath, fileName);

            //  using (var stream = new FileStream(filePath, FileMode.Create))
            //  {
            //      await request.IconUrl.CopyToAsync(stream, cancellationToken);
            //  }
             IconUrlPath = await _fileStorageService.UploadAsync(
                       request.IconUrl.OpenReadStream(),
                       request.IconUrl.FileName,
                      "specializations",
                      cancellationToken);
        }
        var specialization = new Specialization
        {
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            //IconUrl =request.IconUrl!=null? "/uploads/specializations/" + fileName:null,
            IconUrl =request.IconUrl!=null? IconUrlPath:null,
            IsActive =true
        };

        await _repository.AddAsync(
            specialization);

        await _repository.SaveChangesAsync();

        return specialization.Id;
    }
}