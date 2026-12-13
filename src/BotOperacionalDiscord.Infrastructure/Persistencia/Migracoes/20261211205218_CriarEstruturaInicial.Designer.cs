using System;
using BotOperacionalDiscord.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace BotOperacionalDiscord.Infrastructure.Persistencia.Migracoes
{
    [DbContext(typeof(BotOperacionalDbContext))]
    [Migration("20261211205218_CriarEstruturaInicial")]
    partial class CriarEstruturaInicial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("BotOperacionalDiscord.Domain.Chamados.Chamado", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("AtualizadoEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("CriadoEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Descricao")
                        .IsRequired()
                        .HasMaxLength(4000)
                        .HasColumnType("nvarchar(4000)");

                    b.Property<DateTimeOffset?>("EncerradoEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("Prioridade")
                        .HasColumnType("int");

                    b.Property<decimal?>("ResponsavelId")
                        .HasPrecision(20)
                        .HasColumnType("decimal(20,0)");

                    b.Property<string>("ResponsavelNome")
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<string>("Setor")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<decimal>("SolicitanteId")
                        .HasPrecision(20)
                        .HasColumnType("decimal(20,0)");

                    b.Property<string>("SolicitanteNome")
                        .IsRequired()
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("Titulo")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.HasKey("Id");

                    b.ToTable("Chamados");
                });

            modelBuilder.Entity("BotOperacionalDiscord.Domain.Listas.SessaoUsoLista", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("IniciadaEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset?>("LiberadaEmUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("NomeComputador")
                        .IsRequired()
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<string>("ResponsavelNome")
                        .IsRequired()
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<string>("SiglaTorre")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.HasKey("Id");

                    b.HasIndex("SiglaTorre")
                        .IsUnique()
                        .HasFilter("[LiberadaEmUtc] IS NULL");

                    b.ToTable("SessoesUsoLista");
                });
#pragma warning restore 612, 618
        }
    }
}
