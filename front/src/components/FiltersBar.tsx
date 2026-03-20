import React, { useEffect, useRef } from 'react';
import { useForm } from 'react-hook-form';

type FilterValues = {
  service?: string;
  responsibleUserId?: string;
  status?: string;
};

interface FiltersBarProps {
  onChange: (values: FilterValues) => void;
  services: any[];
  users: any[];
  values?: FilterValues;
}

export const FiltersBar: React.FC<FiltersBarProps> = ({ onChange, services, users, values }) => {
  const { register, handleSubmit, reset } = useForm<FilterValues>({ defaultValues: values || {} });

  useEffect(() => {
    if (values) {
      reset(values);
    }
  }, [values, reset]);

  const onSubmit = (values: FilterValues) => {
    onChange(values);
  };

  return (
    <form 
      onSubmit={handleSubmit(onSubmit)}
      style={{
        display: 'flex',
        gap: '1rem',
        marginBottom: '1.5rem',
        backgroundColor: 'var(--surface-color)',
        padding: '1rem',
        borderRadius: '12px',
        boxShadow: '0 2px 4px -1px rgba(0, 0, 0, 0.05)',
        alignItems: 'center'
      }}
    >
      <select 
        {...register('service')}
        style={{ flex: 1, border: '1px solid var(--border-color)', padding: '0.75rem 1rem', borderRadius: '8px', outline: 'none', backgroundColor: 'transparent' }}
      >
        <option value="">Tous les services</option>
        {services.map(s => (
          <option key={s.id} value={s.id}>{s.nom}</option>
        ))}
      </select>
      <select 
        {...register('responsibleUserId')}
        style={{ flex: 1, border: '1px solid var(--border-color)', padding: '0.75rem 1rem', borderRadius: '8px', outline: 'none', backgroundColor: 'transparent' }}
      >
        <option value="">Tous les responsables</option>
        {users.map(u => (
          <option key={u.id} value={u.id}>{u.name || u.userName || u.firstName + ' ' + u.lastName}</option>
        ))}
      </select>
      <select {...register('status')} style={{ flex: 1, border: '1px solid var(--border-color)', padding: '0.75rem 1rem', borderRadius: '8px', outline: 'none', backgroundColor: 'transparent' }}>
        <option value="">Tous les statuts</option>
        <option value="AFaire">À faire</option>
        <option value="EnCours">En cours</option>
        <option value="AttenteClient">En attente</option>
        <option value="Termine">Terminé</option>
        <option value="Archive">Archivé</option>
      </select>
      <button
        type="submit"
        style={{
          padding: '0.75rem 1.5rem',
          background: 'linear-gradient(135deg, #E9540D, #E04511)',
          color: 'white',
          border: 'none',
          borderRadius: '8px',
          fontWeight: '700',
          cursor: 'pointer',
          boxShadow: '0 2px 4px rgba(233, 84, 13, 0.2)',
          fontFamily: 'inherit',
          transition: 'transform 0.1s'
        }}
      >
        Rechercher
      </button>
    </form>
  );
};
