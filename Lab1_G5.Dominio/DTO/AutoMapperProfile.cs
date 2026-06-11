using AutoMapper;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.DTO
{
    public class AutoMapperProfile : Profile
    {

        public AutoMapperProfile()
        {

            CreateMap<TPedido, Pedido>();
            CreateMap<Pedido, TPedido>();
            CreateMap<TCliente, Cliente>();
            CreateMap<Cliente, TCliente>();
            CreateMap<Categorium, TCategorium>();
            CreateMap<TCategorium, Categorium>();
            CreateMap<Producto, TProducto>();
            CreateMap<TProducto, Producto>();
            CreateMap<DetallesPedido, TDetallesPedido>();
            CreateMap<TDetallesPedido, DetallesPedido>();


        }
    }
}
