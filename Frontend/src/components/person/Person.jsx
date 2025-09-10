import { useEffect, useState } from "react";
import PersonForm from "./PersonForm";
import PersonList from "./PersonList";
import { useForm } from "react-hook-form";
import toast from "react-hot-toast";
import axios from "axios";

function Person() {
  const BASE_URL = import.meta.env.VITE_BASE_API_URL + '/people';

  const [person, setPerson] = useState([]);

  const [editData, setEditData] = useState(null);

  useEffect(() => {
    try {
      const loadPeople = async () => {
        var personData = (await axios.get(BASE_URL)).data;
        setPerson(personData);
      }
      loadPeople();
    } catch (error) {
      console.log(error);
      toast.error("Error loading person data");
    } 
    finally {
    }

    
  }, []);

  useEffect(() => {
    methods.reset(editData);
  }, [editData]);

  const defaultFormValues = {
    id: 0,
    firstName: "",
    lastName: "",
  };

  const methods = useForm({
    defaultValues: defaultFormValues,
  });

  const handleFormRest = () => {
    methods.reset(defaultFormValues);
  };

  const handleFormSubmit = (person) => {
    try {
      if (person.id <= 0) {
        console.log("Add");
        setPerson((perviousPerson) => [...perviousPerson, person]);
      } else {
        console.log("Edit");
        setPerson((perviousPerson) =>
          perviousPerson.map((p) => (p.id === person.id ? person : p))
        );
      }
      methods.reset(defaultFormValues);
      toast.success("Person saved successfully");
    } catch (error) {
      toast.error("Error saving person");
    } finally {
    }
  };

  const handlePersonEdit = (person) => {
    setEditData(person);
  };

  const handlePersonDelete = (person) => {
    if (
      !confirm(
        `Are you sure you want to delete ${person.firstName} ${person.lastName}?`
      )
    )
      return;

    try {
      setPerson((perviousPerson) =>
        perviousPerson.filter((p) => p.id !== person.id)
      );
      toast.success("Person deleted successfully");
    } catch (error) {
      toast.error("Error deleting person");
    }
  };

  return (
    
    <div className="min-h-screen bg-gray-50 py-8">
        {BASE_URL}
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 space-y-6">
        <div className="text-center mb-8">
          <h1 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
            Person Management
          </h1>
        </div>

        <PersonForm
          methods={methods}
          onFormReset={handleFormRest}
          onFormSubmit={handleFormSubmit}
        />
        <PersonList
          propleList={person}
          onPersonEdit={handlePersonEdit}
          onPersonDelete={handlePersonDelete}
        />
      </div>
    </div>
  );
}

export default Person;
