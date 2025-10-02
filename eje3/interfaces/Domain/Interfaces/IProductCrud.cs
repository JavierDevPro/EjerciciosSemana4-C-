namespace interfaces.Domain.Interfaces;

public interface IProductCrud<T>
{
    void CreateProduct(T entity);

    IEnumerable<T> ListAllProducts();

    bool Delete(int Id);
}