using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Specializations.UpdateSpecialization;

public class UpdateSpecializationCommandHandler
    : IRequestHandler<UpdateSpecializationCommand, bool>
{
    private readonly ISpecializationRepository _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly IFileStorageService _fileStorageService;

    public UpdateSpecializationCommandHandler(
        ISpecializationRepository repository,
          IWebHostEnvironment environment,
          IFileStorageService fileStorageService
          )
    {
        _repository = repository;
        _environment = environment;
        _fileStorageService = fileStorageService;
    }

    public async Task<bool> Handle(
        UpdateSpecializationCommand request,
        CancellationToken cancellationToken)
    {
        var specialization =
            await _repository.GetByIdAsync(request.Id);
        string IconUrlPath = "";

        if (specialization is null)
            throw new BusinessException("Specialization not found");

        specialization.NameAr = request.NameAr;
        specialization.NameEn = request.NameEn;
        specialization.UpdatedDate = DateTime.Now;
        //specialization.IsActive = request.IsActive;
        if(request.IconUrl != null)
        {
            //      string fileName = Guid.NewGuid().ToString()
            //+ Path.GetExtension(request.IconUrl.FileName);

            //      string folderPath = Path.Combine(
            //          _environment.WebRootPath,
            //          "uploads",
            //          "specializations");

            //      Directory.CreateDirectory(folderPath);

            //      string filePath = Path.Combine(folderPath, fileName);

            //      using (var stream = new FileStream(filePath, FileMode.Create))
            //      {
            //          await request.IconUrl.CopyToAsync(stream, cancellationToken);
            //      }
            IconUrlPath = await _fileStorageService.UploadAsync(
                           request.IconUrl.OpenReadStream(),
                           request.IconUrl.FileName,
                          "specializations",
                          cancellationToken);
            specialization.IconUrl = IconUrlPath;
        }

         _repository.Update(
            specialization);

        await _repository.SaveChangesAsync();

        return true;
    }
}