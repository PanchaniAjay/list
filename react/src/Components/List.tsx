
import React, { useState, useEffect, ChangeEvent, FormEvent } from 'react';
import axios, { AxiosResponse } from 'axios';
import './List.css';

interface IUserRequest {
  name: string;
  age: number | '';
  email: string;
  mobileNumber: string;
}

interface IUser {
  id: number;
  name: string;
  age: number;
  email: string;
  mobileNumber: string;
}

const List: React.FC = () => {
  const [formData, setFormData] = useState<IUserRequest>({
    name: '',
    age: '',
    email: '',
    mobileNumber: '',
  });

  const [userList, setUserList] = useState<IUser[]>([]);
  const [isEditing, setIsEditing] = useState<boolean>(false);
  const [editId, setEditId] = useState<number | null>(null);

  useEffect(() => {
    fetchUserList();
  }, []);

  const fetchUserList = async () => {
    try {
      const res: AxiosResponse<IUser[]> = await axios.get('http://localhost:8085/WeatherForecast/SeticGet');
      setUserList(res.data);
    } catch (err) {
      console.error('Error fetching user list:', err);
    }
  };

  const handleDelete = async (id: number) => {
    const confirmDelete = window.confirm("Are you sure you want to delete this user?");
    if (!confirmDelete) return;

    try {
      await axios.delete(`http://localhost:8085/WeatherForecast/${id}`);
      alert('User deleted successfully!');
      fetchUserList();
    } catch (err) {
      console.error('Delete error:', err);
      alert('Failed to delete user.');
    }
  };

  const handleEdit = (user: IUser) => {
    setIsEditing(true);
    setEditId(user.id);
    setFormData({
      name: user.name,
      age: user.age,
      email: user.email,
      mobileNumber: user.mobileNumber,
    });
  };

  const handleChange = (e: ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === 'age' ? Number(value) || '' : value,
    }));
  };

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (isEditing && editId !== null) {
      try {
        await axios.put(
          `http://localhost:8085/WeatherForecast/${editId}`,
          { id: editId, ...formData },
          { headers: { 'Content-Type': 'application/json' } }
        );	
        alert('User updated successfully!');
        setIsEditing(false);
        setEditId(null);
        setFormData({ name: '', age: '', email: '', mobileNumber: '' });
        fetchUserList();
      } catch (err) {
        console.error('Update error:', err);
        alert('Failed to update user.');
      }
    } 
else {
      try {
        const res = await axios.post(
          'http://localhost:8085/WeatherForecast/SeticPost',
          formData,
          { headers: { 'Content-Type': 'application/json' } }
        );
        alert(res.data?.message ?? 'Data posted successfully!');
        setFormData({ name: '', age: '', email: '', mobileNumber: '' });
        fetchUserList();
      } catch (err) {
        console.error('Submit error:', err);
        alert('Failed to post data.');
      }
    }
  };

  return (
    <div className='main_list'>

    
    <div className="form-container">
      <h2>{isEditing ? 'Update User Data' : 'Submit User Data'}</h2>

      <form onSubmit={handleSubmit}>
        <input type="text" name="name" placeholder="Enter name" value={formData.name} onChange={handleChange} required />
        <input type="number" name="age" placeholder="Enter age" value={formData.age} onChange={handleChange} min={0} required />
        <input type="email" name="email" placeholder="Enter email" value={formData.email} onChange={handleChange} required />
        <input type="text" name="mobileNumber" placeholder="Enter mobile number" value={formData.mobileNumber} onChange={handleChange} required />
        <button type="submit">{isEditing ? 'Update' : 'Submit'}</button>
      </form>

      <h3>User List</h3>
      <table>
        <thead>
          <tr>
            <th>#</th><th>Name</th><th>Age</th><th>Email</th><th>Mobile</th><th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {userList.map((user, index) => (
            <tr key={user.id}>
              <td>{index + 1}</td>
              <td>{user.name}</td>
              <td>{user.age}</td>
              <td>{user.email}</td>
              <td>{user.mobileNumber}</td>
              <td>
                <button onClick={() => handleEdit(user)} style={{ color: 'white', marginRight: '8px' }}>Edit</button>
                <button onClick={() => handleDelete(user.id)} style={{ color: 'white' }}>Delete</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
    </div>
  );
};

export default List;
