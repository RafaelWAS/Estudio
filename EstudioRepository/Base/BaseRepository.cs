using EstudioDomain.Base;
using EstudioRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace EstudioRepository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        protected readonly MyDBContext _myDBContext;

        public BaseRepository(MyDBContext myDBContext)
        {
            _myDBContext = myDBContext;
        }

        public void Create(TypeEntity entity)
        {
            _myDBContext.Add(entity);
            _myDBContext.SaveChanges();
        }

        public TypeEntity ReadById(int id)
        {
            // Filtra no banco (gera WHERE) em vez de carregar a tabela inteira em memoria.
            return _myDBContext.Set<TypeEntity>()
                .FirstOrDefault(entity => entity.Id == id)!;
        }

        public IList<TypeEntity> ReadAll()
        {
            return _myDBContext.Set<TypeEntity>().ToList();
        }

        public void Update(TypeEntity entity)
        {
            var localEntity = _myDBContext.Set<TypeEntity>()
                .Local
                .FirstOrDefault(existingEntity => existingEntity.Id == entity.Id);

            if (localEntity is not null)
            {
                _myDBContext.Entry(localEntity).CurrentValues.SetValues(entity);
                _myDBContext.Entry(localEntity).State = EntityState.Modified;
            }
            else
            {
                _myDBContext.Entry(entity).State = EntityState.Modified;
            }

            _myDBContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _myDBContext.Set<TypeEntity>()
                .FirstOrDefault(e => e.Id == id);
            if (entity is null)
                throw new InvalidOperationException($"Registro {id} nao encontrado.");

            try
            {
                _myDBContext.Remove(entity);
                _myDBContext.SaveChanges();
            }
            catch (Exception ex) when (ex is DbUpdateException or InvalidOperationException)
            {
                // Desfaz a marcação de exclusão, senão o próximo SaveChanges tentaria excluir de novo.
                _myDBContext.Entry(entity).State = EntityState.Unchanged;
                throw new InvalidOperationException("Não foi possível excluir: o registro está sendo utilizado em outro cadastro.");
            }
        }
    }
}
