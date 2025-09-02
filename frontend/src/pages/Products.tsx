import React, { useState } from 'react';
import { Plus, Search, Edit, Trash2, Package } from 'lucide-react';
import { Button } from '../components/ui/button';
import { Input } from '../components/ui/input';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { formatCurrency } from '../lib/utils';

// Mock data - in real app, this would come from API
const mockProducts = [
  {
    productId: 1,
    productCode: 'ELC001',
    productName: 'Laptop Computer',
    description: 'High-performance laptop',
    categoryName: 'Electronics',
    unitOfMeasure: 'PCS',
    purchasePrice: 800.00,
    sellingPrice: 1200.00,
    minStockLevel: 5,
    maxStockLevel: 50,
    currentStock: 25,
    isActive: true,
    createdAt: '2024-01-15T10:30:00Z'
  },
  {
    productId: 2,
    productCode: 'ELC002',
    productName: 'Smartphone',
    description: 'Latest model smartphone',
    categoryName: 'Electronics',
    unitOfMeasure: 'PCS',
    purchasePrice: 400.00,
    sellingPrice: 600.00,
    minStockLevel: 10,
    maxStockLevel: 100,
    currentStock: 50,
    isActive: true,
    createdAt: '2024-01-15T10:30:00Z'
  },
  {
    productId: 3,
    productCode: 'CLT001',
    productName: 'T-Shirt',
    description: 'Cotton t-shirt',
    categoryName: 'Clothing',
    unitOfMeasure: 'PCS',
    purchasePrice: 10.00,
    sellingPrice: 25.00,
    minStockLevel: 20,
    maxStockLevel: 200,
    currentStock: 100,
    isActive: true,
    createdAt: '2024-01-15T10:30:00Z'
  }
];

const Products: React.FC = () => {
  const [searchTerm, setSearchTerm] = useState('');
  const [products] = useState(mockProducts);

  const filteredProducts = products.filter(product =>
    product.productName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    product.productCode.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Products</h1>
          <p className="text-gray-600">Manage your product inventory</p>
        </div>
        <Button>
          <Plus className="h-4 w-4 mr-2" />
          Add Product
        </Button>
      </div>

      {/* Search and Filters */}
      <Card>
        <CardHeader>
          <CardTitle>Search & Filter</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="flex space-x-4">
            <div className="flex-1">
              <div className="relative">
                <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 h-4 w-4" />
                <Input
                  placeholder="Search products..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Products Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {filteredProducts.map((product) => (
          <Card key={product.productId} className="hover:shadow-lg transition-shadow">
            <CardHeader>
              <div className="flex items-center justify-between">
                <div className="flex items-center space-x-2">
                  <Package className="h-5 w-5 text-blue-600" />
                  <CardTitle className="text-lg">{product.productName}</CardTitle>
                </div>
                <div className="flex space-x-1">
                  <Button variant="ghost" size="icon">
                    <Edit className="h-4 w-4" />
                  </Button>
                  <Button variant="ghost" size="icon">
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>
              <CardDescription>{product.productCode}</CardDescription>
            </CardHeader>
            <CardContent className="space-y-3">
              <div>
                <p className="text-sm text-gray-600">{product.description}</p>
                <p className="text-sm font-medium text-blue-600">{product.categoryName}</p>
              </div>
              
              <div className="grid grid-cols-2 gap-4 text-sm">
                <div>
                  <p className="text-gray-500">Purchase Price</p>
                  <p className="font-medium">{formatCurrency(product.purchasePrice)}</p>
                </div>
                <div>
                  <p className="text-gray-500">Selling Price</p>
                  <p className="font-medium">{formatCurrency(product.sellingPrice)}</p>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-4 text-sm">
                <div>
                  <p className="text-gray-500">Current Stock</p>
                  <p className={`font-medium ${
                    product.currentStock <= product.minStockLevel ? 'text-red-600' : 'text-green-600'
                  }`}>
                    {product.currentStock} {product.unitOfMeasure}
                  </p>
                </div>
                <div>
                  <p className="text-gray-500">Min Level</p>
                  <p className="font-medium">{product.minStockLevel} {product.unitOfMeasure}</p>
                </div>
              </div>

              <div className="pt-2 border-t">
                <div className="flex justify-between items-center">
                  <span className="text-sm text-gray-500">Status</span>
                  <span className={`px-2 py-1 rounded-full text-xs font-medium ${
                    product.isActive 
                      ? 'bg-green-100 text-green-800' 
                      : 'bg-red-100 text-red-800'
                  }`}>
                    {product.isActive ? 'Active' : 'Inactive'}
                  </span>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {filteredProducts.length === 0 && (
        <Card>
          <CardContent className="text-center py-12">
            <Package className="h-12 w-12 text-gray-400 mx-auto mb-4" />
            <h3 className="text-lg font-medium text-gray-900 mb-2">No products found</h3>
            <p className="text-gray-600">
              {searchTerm ? 'Try adjusting your search terms' : 'Get started by adding your first product'}
            </p>
          </CardContent>
        </Card>
      )}
    </div>
  );
};

export default Products;
